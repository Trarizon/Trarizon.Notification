using System.CodeDom.Compiler;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Trarizon.Library.Notification.Generators;

[Generator]
public partial class BindingsGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
context.RegisterSourceOutput(
    context.SyntaxProvider
        .CreateSyntaxProvider(
            predicate: (syntaxNode, _) => syntaxNode is ClassDeclarationSyntax,
            transform: (ctx, _) => (ClassDeclarationSyntax)ctx.Node
        ),
    (spc, classDecl) =>
    {
        spc.AddSource(
            $"{classDecl.Identifier.Text}.g.cs",
            $@"
            namespace Trarizon.Library.Notification.Run;
            public partial class {classDecl.Identifier.Text}
            {{
                public int Hahaha {{ get; }}
            }}
            ");
    });


        // var views = context.SyntaxProvider
        //     .ForAttributeWithMetadataName(
        //         BindNotificationsAttributeTypeFMName,
        //         (node, cancellationToken) => true,
        //         Parse
        //     )
        //     .Where(x => x.IsSuccess)
        //     .Select((x, ct) => x.Value);


        // var bindingRules = context.SyntaxProvider
        //     .ForAttributeWithMetadataName(
        //         BindingRulesAttributeFMName,
        //         (n, token) => n is TypeDeclarationSyntax,
        //         ParseBindingRules
        //     )
        //     .SelectMany((x, ct) => x)
        //     .Collect();

        // views.Combine(bindingRules);

        // context.RegisterSourceOutput(views.Combine(bindingRules), (context, src) =>
        // {
        //     var sw = new StringWriter();
        //     using var writer = new IndentedTextWriter(sw);
        //     Emit(writer, src.Left, new EmitContext(src.Right));

        //     context.AddSource(
        //         src.Left.GeneratedFileName + ".g.cs",
        //         sw.ToString()
        //     );
        // });

    }

    public record NotifiableModelInfo(
        string Expression,
        string TypeFQName,
        NotifiableModelInfo? Parent
    );
}
