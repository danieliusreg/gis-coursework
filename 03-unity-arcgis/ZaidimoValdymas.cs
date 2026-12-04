
using UnityEngine;
using TMPro;

public class ZaidimoValdymas : MonoBehaviour
{
    public TMP_Text taskuTekstas;
    public int surinkta = 0;
    public int viso = 5;

    public void PridetiTaska()
    {
        surinkta++;

        taskuTekstas.text = "Surinkta: " + surinkta + " / " + viso;

        if (surinkta == viso)
        {
            taskuTekstas.text = "Laimejai!";
        }
    }
}
