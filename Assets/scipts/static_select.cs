using UnityEngine;
using TMPro; // Ensure TextMesh Pro namespace is used for TMP_Dropdown
using System.Collections.Generic;

public static class SelectedCharacterManager
{
    // Stores mapping of player IDs to selected characters
    public static Dictionary<int, string> PlayerCharacterMap = new Dictionary<int, string>();

    // Assigns characters to players based on TMP_Dropdown selections
    public static void AssignCharacter(List<int> playerInputIDs, GameObject canvas)
    {
        // Find all parent objects with the tag "player_select"
        GameObject[] parentObjects = GameObject.FindGameObjectsWithTag("player_select");

        // If no objects found, log a warning and return
        if (parentObjects.Length == 0)
        {
            Debug.LogWarning("No parent objects found with the specified tag!");
            return;
        }

        List<string> selectedCharacters = new List<string>();

        // Loop through each parent object
        foreach (GameObject parentObject in parentObjects)
        {
            // Find all TMP_Dropdown components in all children of this object (including nested children)
            TMP_Dropdown[] dropdowns = parentObject.GetComponentsInChildren<TMP_Dropdown>();

            // Loop through all dropdowns and add the selected character text to the list
            foreach (TMP_Dropdown dropdown in dropdowns)
            {
                if (dropdown.value != 0) // Check if a valid selection is made (not default)
                {
                    string selectedText = dropdown.options[dropdown.value].text;
                    selectedCharacters.Add(selectedText);
                }
            }
        }

        // Iterate through player IDs and assign selected characters
        for (int i = 0; i < playerInputIDs.Count; i++)
        {
            int playerId = playerInputIDs[i];

            // If there aren't enough selected characters for all players, log a warning
            if (i >= selectedCharacters.Count)
            {
                Debug.LogWarning($"Not enough dropdown selections for player {playerId}. Skipping.");
                continue;
            }

            // Get the selected character for this player
            string selectedCharacter = selectedCharacters[i];

            // Assign the character to the player ID in the map
            if (PlayerCharacterMap.ContainsKey(playerId))
            {
                PlayerCharacterMap[playerId] = selectedCharacter;
            }
            else
            {
                PlayerCharacterMap.Add(playerId, selectedCharacter);
            }

            Debug.Log($"Assigned character '{selectedCharacter}' to player {playerId}.");
        }
    }

    // Removes a player's character mapping
    public static void RemovePlayer(int playerId)
    {
        if (PlayerCharacterMap.ContainsKey(playerId))
        {
            PlayerCharacterMap.Remove(playerId);
            Debug.Log($"Removed player {playerId} from character map.");
        }
        else
        {
            Debug.LogWarning($"Player {playerId} not found in character map.");
        }
    }
}
