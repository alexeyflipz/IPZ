using UnityEngine;
using System.Collections.Generic;

public interface IGameComponent
{
    void Render();
}

public class Enemy : IGameComponent
{
    public void Render()
    {
        Debug.Log("Render Enemy");
    }
}

public class Tree : IGameComponent
{
    public void Render()
    {
        Debug.Log("Render Tree");
    }
}

public class Building : IGameComponent
{
    public void Render()
    {
        Debug.Log("Render Building");
    }
}

public class Group : IGameComponent
{
    private string name;

    private List<IGameComponent> children =
        new List<IGameComponent>();

    public Group(string name)
    {
        this.name = name;
    }

    public void Add(IGameComponent component)
    {
        children.Add(component);
    }

    public void Remove(IGameComponent component)
    {
        children.Remove(component);
    }

    public void Render()
    {
        Debug.Log("Render Group: " + name);

        foreach (var child in children)
        {
            child.Render();
        }
    }
}

public class Lab18_Composite : MonoBehaviour
{
    void Start()
    {
        Enemy enemy = new Enemy();
        Tree tree = new Tree();
        Building building = new Building();

        Group mainGroup = new Group("Main Group");

        mainGroup.Add(enemy);
        mainGroup.Add(tree);
        mainGroup.Add(building);

        Debug.Log("=== Simple group ===");
        mainGroup.Render();

        Group nestedGroup = new Group("Nested Group");

        nestedGroup.Add(new Enemy());
        nestedGroup.Add(new Tree());

        mainGroup.Add(nestedGroup);

        Debug.Log("=== Composite hierarchy ===");
        mainGroup.Render();

        mainGroup.Remove(building);

        Debug.Log("=== After removing building ===");
        mainGroup.Render();
    }
}