using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEditor.Rendering.LookDev;
public class select_menu : MonoBehaviour
{  private HashSet<int> joinedPlayers = new HashSet<int>();
GameObject canvas;

     public void StartGame()
    {SelectedCharacterManager.AssignCharacter(PrefabSpawner.playerInputIDs, canvas);
       SceneManager.LoadScene("test ground");
    }
   public void back()
   { SceneManager.LoadScene(0); }
}