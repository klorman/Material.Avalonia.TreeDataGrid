using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Controls.Models.TreeDataGrid;
using Avalonia.Media;
using Material.Avalonia.TreeDataGrid.Demo.Models;

namespace Material.Avalonia.TreeDataGrid.Demo.ViewModels;

public sealed class MainWindowViewModel
{
    public MainWindowViewModel()
    {
        People = CreatePeople();
        FileTree = CreateFileTree();

        OldFlatSource = new FlatTreeDataGridSource<Person>(People)
        {
            Columns =
            {
                new TextColumn<Person, string>("First name", person => person.FirstName, new GridLength(180)),
                new TextColumn<Person, string>("Last name", person => person.LastName, new GridLength(180)),
                new TextColumn<Person, int>(
                    "Age",
                    person => person.Age,
                    new GridLength(80),
                    new TextColumnOptions<Person>
                    {
                        TextAlignment = TextAlignment.Right
                    }),
                new TextColumn<Person, string>("City", person => person.City, GridLength.Star),
                new CheckBoxColumn<Person>("Active", person => person.IsActive,
                    (person, value) => person.IsActive = value, new GridLength(96))
            }
        };

        OldHierarchicalSource = new HierarchicalTreeDataGridSource<FileNode>(FileTree)
        {
            Columns =
            {
                new HierarchicalExpanderColumn<FileNode>(
                    new TextColumn<FileNode, string>("Name", node => node.Name, GridLength.Star),
                    node => node.Children),
                new TextColumn<FileNode, string>("Kind", node => node.Kind, new GridLength(140)),
                new TextColumn<FileNode, long>(
                    "Size",
                    node => node.Size,
                    new GridLength(120),
                    new TextColumnOptions<FileNode>
                    {
                        TextAlignment = TextAlignment.Right
                    })
            }
        };
    }

    public ObservableCollection<Person> People { get; }

    public ObservableCollection<FileNode> FileTree { get; }

    public FlatTreeDataGridSource<Person> OldFlatSource { get; }

    public HierarchicalTreeDataGridSource<FileNode> OldHierarchicalSource { get; }

    private static ObservableCollection<Person> CreatePeople()
    {
        return
        [
            new Person("Eleanor", "Pope", 32, "London", true),
            new Person("Jeremy", "Navarro", 74, "Madrid", false),
            new Person("Mina", "Berg", 41, "Oslo", true),
            new Person("Nikolai", "Volkov", 28, "Riga", true),
            new Person("Amelia", "Chen", 36, "Vancouver", false)
        ];
    }

    private static ObservableCollection<FileNode> CreateFileTree()
    {
        return
        [
            new FileNode(
                "src",
                "Folder",
                children:
                [
                    new FileNode("Material.Avalonia.TreeDataGrid", "Project", children:
                    [
                        new FileNode("MaterialTreeDataGridStyles.axaml", "Style", 1394),
                        new FileNode("TreeDataGrid.axaml", "Style", 3233),
                        new FileNode("TextColumnAlignmentProvider.cs", "C#", 1530)
                    ]),
                    new FileNode("Converters", "Folder", children:
                    [
                        new FileNode("TreeDataGridSourceColumnAlignmentToDockConverter.cs", "C#", 994)
                    ])
                ]),
            new FileNode(
                "samples",
                "Folder",
                children:
                [
                    new FileNode("Material.Avalonia.TreeDataGrid.Demo", "Project")
                ]),
            new FileNode("README.md", "Markdown", 5400),
            new FileNode("LICENSE", "Text", 1100)
        ];
    }
}
