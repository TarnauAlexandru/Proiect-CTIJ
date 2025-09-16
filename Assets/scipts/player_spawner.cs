using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterSpawner : MonoBehaviour
{
    public Transform[] spawnPoints; // Spawn points for multiple players
    public InputActionAsset inputActions; // Reference to the Input Action Asset
    public int maxPlayers = 4; // Maximum number of players

    private int currentInputMapIndex = 0; // Keeps track of the next input map index

    void Start()
    {
        int spawnIndex = 0;
        int playerCount = 0;

        // Loop through the PlayerCharacterMap in SelectedCharacterManager
        foreach (var entry in SelectedCharacterManager.PlayerCharacterMap)
        {
            int playerId = entry.Key; // Using playerId from the map
            string character = entry.Value;
            Debug.Log($"Spawning character '{character}' for player ID {playerId}");

            // Normalize character name for consistency
            character = character.ToLower(); // Ensure lowercase for folder consistency

            // Load character prefab from Resources
            GameObject spawnedCharacter = Resources.Load<GameObject>($"Characters/{character}");
            if (spawnedCharacter != null)
            {
                // Get the next spawn point (loop if needed)
                Transform spawnPoint = spawnPoints[spawnIndex];
                GameObject playerCharacter = Instantiate(spawnedCharacter, spawnPoint.position, spawnPoint.rotation);

                // Add the PlayerInput component to handle input actions
                PlayerInput playerInput = playerCharacter.AddComponent<PlayerInput>();
                playerInput.actions = inputActions; // Assign the InputActionAsset
                playerInput.defaultActionMap = "Player"; // Default action map for your characters

                // The playerIndex is automatically assigned when the PlayerInput is created
                // No need to assign it manually

                // Assign controls based on character type
                if (character == "awp")
                {
                    var awpScript = playerCharacter.GetComponent<awp>();
                    if (awpScript != null)
                    {
                        // Call AssignControls and pass the next input map index
                        awpScript.AssignControls(currentInputMapIndex + 1); // Convert to 1-based indexing
                    }
                    else
                    {
                        Debug.LogError($"The spawned character '{character}' does not have an awp script attached.");
                    }
                }
                else if (character == "shotgun")
                {
                    var shotgunScript = playerCharacter.GetComponent<shotgun>();
                    if (shotgunScript != null)
                    {
                        // Call AssignControls and pass the next input map index
                        shotgunScript.AssignControls(currentInputMapIndex + 1); // Convert to 1-based indexing
                    }
                    else
                    {
                        Debug.LogError($"The spawned character '{character}' does not have a shotgun script attached.");
                    }
                }
                else
                {
                    Debug.LogError($"Unsupported character type '{character}'");
                }

                // Ensure the spawn index loops
                spawnIndex = (spawnIndex + 1) % spawnPoints.Length;

                // Move to the next input map
                currentInputMapIndex = (currentInputMapIndex + 1) % maxPlayers;
                playerCount++;
            }
            else
            {
                Debug.LogError($"Character prefab '{character}' not found in Resources/Characters folder.");
            }
        }
    }
}
