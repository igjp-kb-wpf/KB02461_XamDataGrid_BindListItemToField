# XamDataGrid フィールドにコレクションの n 番目の値をバインドする方法

XamDataGrid のフィールドに、コレクションの n 番目の要素の値をバインドするサンプルです。
`Field` の `BindingType` に `UseAlternateBinding` を指定し、`AlternateBinding` で `Children[2].Name` のように n 番目の要素を指定します。

詳しい解説は、KB 記事「[XamDataGrid フィールドにコレクションの n 番目の値をバインドする方法](https://kb.jp.infragistics.com/?p=2461)」を参照してください。

## ポイント

- [MainWindow.xaml](KB2461_BindingListItemToField/MainWindow.xaml): 2 つ目の `Field` で、`BindingType="UseAlternateBinding"` と `AlternateBinding="{Binding Children[2].Name, Mode=TwoWay}"` を指定しています。
- [MainWindowViewModel.cs](KB2461_BindingListItemToField/MainWindowViewModel.cs): 子要素 (`Children`) を 4 件ずつ持つ 5 件のデータを作っています。

## 実行方法

Visual Studio でソリューション `KB2461_BindingListItemToField.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.8 で、Infragistics WPF 19.2 のアセンブリ (`InfragisticsWPF4.*`) を参照します。作成時点の版のまま保存してあるため、実行には Infragistics WPF 19.2 のインストールが必要です。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
