using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Trarizon.Library.Functional;
using Trarizon.Library.Roslyn;
using Trarizon.Library.Roslyn.Collections;
using Trarizon.Library.Roslyn.Emitting;
using Trarizon.Library.Roslyn.Extensions;
using Trarizon.Library.Roslyn.SourceInfos;
using Trarizon.Library.Roslyn.SourceInfos.CSharp;

namespace Trarizon.Library.Notification.Generators;

partial class BindingsGenerator
{
    private const string BindNotificationsAttributeTypeFMName = "Trarizon.Library.Notification.Attributes.BindNotificationsAttribute";
    private const string BindPropertyAttributeTypeFQName = "Trarizon.Library.Notification.Attributes.BindPropertyAttribute";

    private const string BindingRulesAttributeFMName = "Trarizon.Library.Notification.Attributes.BindingRulesAttribute";
    private const string BindingRuleAttributeFQMName = "Trarizon.Library.Notification.Attributes.BindingRuleAttribute`2";

    private Result<BindingViewTypeInfo, IEnumerable<string>> Parse(GeneratorAttributeSyntaxContext context, CancellationToken cancellationToken)
    {
        var symbol = (INamedTypeSymbol)context.TargetSymbol;

        var parseContext = new ParseContext(
            InpcSymbol: context.SemanticModel.Compilation.GetTypeByMetadataName(Constants.INotifyPropertyChangedFQMName)!,
            BindPropertyAttrSymbol: context.SemanticModel.Compilation.GetTypeByMetadataName(BindPropertyAttributeTypeFQName)!,
            o: context.SemanticModel
        );

        // 获取标记了BindPropertyAttribute的属性和字段
        var bindingsRes = symbol.GetMembers()
            .Select(m =>
            {
                if (m is not IFieldSymbol or IPropertySymbol)
                    return Result.Failure("");

                if (!m.TryGetAttributeData(parseContext.BindPropertyAttrSymbol, out var attr))
                    return Result.Failure("");

                var propExpr = attr.GetConstructorArgument(0).GetConstantValueOrDefault<string>();

                if (propExpr is null)
                    return Result.Failure("");

                if (string.IsNullOrEmpty(propExpr))
                    return Result.Failure("");

                var propExprRes = ParsePropertyExpression(parseContext, symbol, propExpr);

                if (propExprRes.TryGetError(out var error))
                    return error;

                return Result.Success(new BindingInfo(
                    Control: new BindingControlInfo(
                        TypeFQName: m.ContainingType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
                        PropertyName: m.Name
                    ),
                    Properties: propExprRes.Value
                )).Build<string>();
            });

        var bindings = bindingsRes.Collect();
        if (bindings.IsFailure)
        {
            return Result.Failure(bindingsRes.WhereIsFailure());
        }

        return new BindingViewTypeInfo(
            GeneratedFileName: EmittingHelpers.ToFileNameString(symbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)),
            TypeHierarchy: TypeHierarchyInfo.Create(symbol, (TypeDeclarationSyntax)context.TargetNode),
            Bindings: bindings.Value.ToSequenceEquatableImmutableArray()
        );
    }

    private Result<SequenceEquatableImmutableArray<BindingPropertyInfo>, string> ParsePropertyExpression(ParseContext context, INamedTypeSymbol symbol, string expression)
    {
        var splits = expression.Split('.');
        ITypeSymbol parentType = symbol;
        List<BindingPropertyInfo> propertyInfos = [];
        foreach (var s in splits)
        {
            if (!CodeHelpers.IsValidIdentifier(s))
                return Result.Failure("Invalid property expression.");

            var member = parentType.GetMembers().FirstOrDefault(x => x is IPropertySymbol or IFieldSymbol && x.Name == s);
            if (member is null)
                return Result.Failure($"Unknown property or field '{s}'");

            if (member is IFieldSymbol field)
                parentType = field.Type;
            else
                parentType = ((IPropertySymbol)member).Type;

            propertyInfos.Add(new BindingPropertyInfo(
                TypeFQName: parentType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
                Expression: s));
            // Take properties that implements INotifyPropertyChanged, only the last one is allow to not implements it.
            if (!parentType.IsImplements(context.InpcSymbol))
                break;
        }
        return Result.Success(propertyInfos.ToSequenceEquatableImmutableArray());
    }

    record ParseContext(
        SemanticModel o,
        INamedTypeSymbol InpcSymbol,
        INamedTypeSymbol BindPropertyAttrSymbol
    );

    record BindingControlInfo(
        string TypeFQName,
        string PropertyName
    );

    record BindingPropertyInfo(
        string TypeFQName,
        string Expression
    );

    record BindingInfo(
        BindingControlInfo Control,
        SequenceEquatableImmutableArray<BindingPropertyInfo> Properties
    );

    record BindingViewTypeInfo(
        string GeneratedFileName,
        TypeHierarchyInfo TypeHierarchy,
        SequenceEquatableImmutableArray<BindingInfo> Bindings
    );



    // --------



    private SequenceEquatableImmutableArray<BindingRuleInfo> ParseBindingRules(GeneratorAttributeSyntaxContext context, CancellationToken cancellationToken)
    {
        var ctx = (
            SemanticModel: context.SemanticModel,
            BindingRuleAttrSymbol: context.SemanticModel.Compilation.GetTypeByMetadataName(BindingRuleAttributeFQMName)!
        );

        var symbol = (INamedTypeSymbol)context.TargetSymbol;

        var attrs = symbol.GetAttributeDatas(ctx.BindingRuleAttrSymbol)
            .Select(attr =>
            {
                if (attr.AttributeClass is null)
                    return Optional.None;

                var controlType = attr.AttributeClass!.TypeArguments[0];
                var sourceType = attr.AttributeClass.TypeArguments[1];
                var controlValuePropertyName = attr.GetConstructorArgument(0).GetConstantValueOrDefault<string>();
                var controlValueChangedEventName = attr.GetConstructorArgument(1).GetConstantValueOrDefault<string>();

                if (controlValuePropertyName is null || controlValueChangedEventName is null)
                    return Optional.None;

                return Optional.Of(new BindingRuleInfo(
                    ControlTypeFQName: controlType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
                    SourceTypeFQName: sourceType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
                    ControlValuePropertyName: controlValuePropertyName ?? "",
                    ControlValueChangedEventName: controlValueChangedEventName ?? ""
                ));
            })
            .WhereHasValue();

        return attrs.ToSequenceEquatableImmutableArray();
    }

    record BindingRulesInfo(
        TypeHierarchyInfo TypeHierarchy,
        SequenceEquatableImmutableArray<BindingRuleInfo> Rules
    );

    record BindingRuleInfo(
        string ControlTypeFQName,
        string SourceTypeFQName,
        string ControlValuePropertyName,
        string ControlValueChangedEventName
    );
}
