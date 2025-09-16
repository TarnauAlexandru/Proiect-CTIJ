using UnityEngine;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

public class HealthBarObj : MonoBehaviour
{
    public UnityEngine.UI.Image healthFill; // Referința la imaginea verde

    // Funcție pentru a seta procentajul sănătății
    public void SetHealth(float healthPercentage)
    {
        if (healthFill != null)
        {
            healthFill.fillAmount = Mathf.Clamp01(healthPercentage);
        }
    }
}