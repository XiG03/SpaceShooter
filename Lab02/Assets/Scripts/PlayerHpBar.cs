using UnityEngine;
using UnityEngine.UI;

public class PlayerHpBar : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public Slider hpSlider;

    void Start()
    {
        hpSlider.wholeNumbers = true;
        hpSlider.minValue = 0;
        hpSlider.maxValue = playerHealth.maxHP;
        hpSlider.value = playerHealth.currentHP;
    }

    void Update()
    {
        hpSlider.value = playerHealth.currentHP;
    }
}
