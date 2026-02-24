using UnityEngine;

public class Finish : MonoBehaviour
{

    private bool _isActivated = false;
    // МАССИВ всех спрайтов внутри (половинок сундука)
    private SpriteRenderer[] _childRenderers;
    
    [Header("Glow Settings")]
    [SerializeField] private Color glowColor = Color.yellow; // Цвет сияния
    [SerializeField] private float glowSpeed = 2f;           // Скорость мерцания
    private Color _originalColor;
    void Start()
    {
        // Ищем все SpriteRenderer во всех вложенных объектах
        _childRenderers = GetComponentsInChildren<SpriteRenderer>();
        
        if (_childRenderers.Length > 0)
        {
            _originalColor = _childRenderers[0].color;
        }
    }

    void Update()
    {
        // Рассчитываем яркость постоянно, без условий
        float brightness = 1f + (Mathf.Sin(Time.time * glowSpeed) + 1f) * 0.75f; 

        // Применяем свечение ко всем частям сундука
        foreach (SpriteRenderer sr in _childRenderers)
        {
            sr.color = new Color(
                _originalColor.r * brightness, 
                _originalColor.g * brightness, 
                _originalColor.b * brightness, 
                _originalColor.a
            );
        }
    }   
    
    public void Activate()
    {
        _isActivated = true;
    }
    public void FinishLevel()
    {
        if (_isActivated)
        {
          gameObject.SetActive(false);  
        }
        
    }
}
