using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
public class Health : MonoBehaviour
{
    public static Health instance;

    public int maxHealth = 10;
    public string gameOverScene = "GameOver";

    private float health;
    private Label label;
    private VisualElement fill;

    void Awake()
    {
        instance = this;
    }

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        label = root.Q<Label>("health-label");
        fill = root.Q("health-bar-fill");

        health = maxHealth;
        UpdateUI();
    }

    public void TakeDamage(float amount)
    {
        health -= amount;
        UpdateUI();

        if (health <= 0)
            SceneManager.LoadScene(gameOverScene);
    }

    void UpdateUI()
    {
        label.text = (int)health + " / " + maxHealth;
        fill.style.width = Length.Percent(Mathf.Max(health, 0) / maxHealth * 100f);
    }
}