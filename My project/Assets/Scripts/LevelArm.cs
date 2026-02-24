using UnityEngine;

public class LevelArm : MonoBehaviour
{
    private Finish _finish;
    [Header("Floating Settings")]
    [SerializeField] private float amplitude = 0.1f; // Высота парения
    [SerializeField] private float speed = 2f;      // Скорость парения
    private Vector3 _startPosition;
    void Start()
    {
        _finish = GameObject.FindGameObjectWithTag("Finish").GetComponent<Finish>();
        // Запоминаем начальную точку, чтобы парить относительно неё
        _startPosition = transform.position;
    }
    void Update()
    {
        // Магия синуса: создаем плавное колебание по оси Y
        float newY = _startPosition.y + Mathf.Sin(Time.time * speed) * amplitude;
        transform.position = new Vector3(_startPosition.x, newY, _startPosition.z);
        transform.Rotate(Vector3.up * 100f * Time.deltaTime);
    }
    public void ActivateLevelArm()
    {
        _finish.Activate();
        gameObject.SetActive(false);
    }
}
