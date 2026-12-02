using System;
using Trarizon.Notification.Collections;
ObservableList<int> list = [1, 2, 3, 45];

string? str = default;

M(str, str => N(str));


void M<T>(T val, Action<T> action)
    => action(val);


void N<T>(T val) where T : notnull { }