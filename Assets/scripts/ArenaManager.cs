using System.Collections.Generic;
using UnityEngine;

public class ArenaManager : MonoBehaviour
{
    private List<Interactable> interactables = new List<Interactable>();

    private void Start()
    {
        Interactable[] found = FindObjectsByType<Interactable>(FindObjectsSortMode.None);
        interactables.AddRange(found);

        Debug.Log("Arena has " + interactables.Count + " objects:");

        foreach (Interactable item in interactables)
        {
            item.Describe();
        }
    }
}
