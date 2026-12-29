using UnityEngine;
using UnityEngine.UI;

public class HPView : MonoBehaviour
{
    [SerializeField]private Slider HPSlider;

    public void UpdateHP(int currentHP,int maxHP)
    {
        HPSlider.value = (float)currentHP / maxHP;
    }
}
