# Material.Avalonia.TreeDataGrid

Material Design styles for the Avalonia `TreeDataGrid` control.

This package ports the last open `Material.Avalonia.TreeDataGrid` styles to the community `TreeDataGrid` package by Wieslaw Soltes and targets Avalonia 12.

## Links

- [Material.Avalonia](https://github.com/AvaloniaCommunity/Material.Avalonia)
- [TreeDataGrid](https://github.com/wieslawsoltes/TreeDataGrid)
- [Avalonia](https://github.com/AvaloniaUI/Avalonia)

## Install

```shell
dotnet add package Material.Avalonia.TreeDataGrid
```

## Use

Add `MaterialTheme` and `MaterialTreeDataGridStyles` to `App.axaml`:

```xml
<Application xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:themes="clr-namespace:Material.Styles.Themes;assembly=Material.Styles"
             xmlns:treeDataGrid="clr-namespace:Material.Avalonia.TreeDataGrid;assembly=Material.Avalonia.TreeDataGrid"
             x:Class="MyApp.App">
  <Application.Styles>
    <themes:MaterialTheme BaseTheme="Light" PrimaryColor="Purple" SecondaryColor="Lime" />
    <treeDataGrid:MaterialTreeDataGridStyles />
  </Application.Styles>
</Application>
```

Then use the `TreeDataGrid` control from the `TreeDataGrid` package.

## Old API: Flat Source

```csharp
using System.Collections.ObjectModel;
using Avalonia.Controls.Models.TreeDataGrid;

public sealed class MainWindowViewModel
{
    private readonly ObservableCollection<Person> _people =
    [
        new("Eleanor", "Pope", 32),
        new("Jeremy", "Navarro", 74),
    ];

    public FlatTreeDataGridSource<Person> FlatSource { get; }

    public MainWindowViewModel()
    {
        FlatSource = new FlatTreeDataGridSource<Person>(_people)
        {
            Columns =
            {
                new TextColumn<Person, string>("First name", x => x.FirstName),
                new TextColumn<Person, string>("Last name", x => x.LastName),
                new TextColumn<Person, int>("Age", x => x.Age),
            },
        };
    }
}

public sealed record Person(string FirstName, string LastName, int Age);
```

```xml
<TreeDataGrid Source="{Binding FlatSource}" />
```

## Old API: Hierarchical Source

```csharp
using System.Collections.ObjectModel;
using Avalonia.Controls.Models.TreeDataGrid;

public sealed class MainWindowViewModel
{
    private readonly ObservableCollection<Node> _nodes =
    [
        new("src", "Folder", [new("App.axaml", "File")]),
        new("README.md", "File"),
    ];

    public HierarchicalTreeDataGridSource<Node> HierarchicalSource { get; }

    public MainWindowViewModel()
    {
        HierarchicalSource = new HierarchicalTreeDataGridSource<Node>(_nodes)
        {
            Columns =
            {
                new HierarchicalExpanderColumn<Node>(
                    new TextColumn<Node, string>("Name", x => x.Name),
                    x => x.Children),
                new TextColumn<Node, string>("Type", x => x.Type),
            },
        };
    }
}

public sealed record Node(string Name, string Type, ObservableCollection<Node>? Children = null);
```

```xml
<TreeDataGrid Source="{Binding HierarchicalSource}" />
```

## Avalonia 12 XAML API

```xml
<TreeDataGrid ItemsSource="{Binding People}">
  <TreeDataGridTextColumn Header="First name" Binding="{Binding FirstName}" />
  <TreeDataGridTextColumn Header="Last name" Binding="{Binding LastName}" />
  <TreeDataGridTextColumn Header="Age" Binding="{Binding Age}" />
</TreeDataGrid>
```

See `samples/Material.Avalonia.TreeDataGrid.Demo` for complete flat, hierarchical, and XAML column examples.

## Build

```shell
dotnet restore Material.Avalonia.TreeDataGrid.slnx
dotnet build Material.Avalonia.TreeDataGrid.slnx -c Release --no-restore
dotnet pack src/Material.Avalonia.TreeDataGrid/Material.Avalonia.TreeDataGrid.csproj -c Release --no-build -o artifacts/packages
```

## License

MIT.
