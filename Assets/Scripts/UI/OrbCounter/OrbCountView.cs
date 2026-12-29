using TMPro;
using UnityEngine;

public class OrbCountView : MonoBehaviour
{
    [SerializeField]TextMeshProUGUI OrbCountText;

    public void UpdateOrbCount(int current,int max)
    {
        OrbCountText.text = $"{current}/{max}";
    }
}
