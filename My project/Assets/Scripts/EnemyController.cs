using UnityEngine;
using UnityEngine.Rendering;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private float walkDistance = 6f;
    [SerializeField] private float patrolSpeed = 1f;
    [SerializeField] private float chasingSpeed = 3f;
    [SerializeField] private float timeToWait = 5f;
    [SerializeField] private float timeToChase = 3f;
    [SerializeField] private float minDistanceToPlayer = 1.5f;
    [SerializeField] private GameObject alertIcon; 

    [Header("Game Theory Settings")]
    [SerializeField] private Transform treasureTransform; // Перетащи сюда сундук!
    [SerializeField] private float maxProtectionRadius = 8f; // Радиус, дальше которого он не пойдет
    
    [SerializeField] private Animator animator;


    private Rigidbody2D _rb;
    private Transform _playerTransform;
    private Vector2 _leftBoundaryPosition;
    private Vector2 _rightBoundaryPosition;
    private Vector2 _nextPoint;

    private bool _isFacingRight = true;
    private bool _isWait = false;
    private bool _isChasingPlayer = false;

    private float _waitTime;
    private float _chaseTime;
    private float _walkSpeed;

    public bool IsFacingRight
    {
        get => _isFacingRight;
    }

    public void StartChasingPlayer()
    {
        _isChasingPlayer = true;
        _chaseTime = timeToChase;
        _walkSpeed = chasingSpeed;

        if (alertIcon != null) alertIcon.SetActive(true); // Показываем знак!
    }
    private void Start()
    {
        _playerTransform = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        _rb = GetComponent<Rigidbody2D>();
        _leftBoundaryPosition = transform.position;
        _rightBoundaryPosition = _leftBoundaryPosition + Vector2.right * walkDistance;
        _waitTime = timeToWait;
        _chaseTime = timeToChase;
        _walkSpeed = patrolSpeed;
    }

    private void Update()
    {
       // Анимация работает, если враг не в режиме ожидания ИЛИ если он в режиме погони
        float movementFactor = (!_isWait || _isChasingPlayer) ? 1f : 0f;
        animator.SetFloat("speedX", movementFactor);

        // Передаем это значение в аниматор. 
        // Теперь, если ты в инспекторе поставишь patrolSpeed = 10, 
        // аниматор все равно будет получать 1 (бег) или 0 (покой).
        animator.SetFloat("speedX", movementFactor);
        if (_isChasingPlayer)
        {
            StartChasingTimer();
            CheckTreasureDistance();
        }

        if (_isWait && !_isChasingPlayer)
        {
           StartWaitTimer();
        }
        

        if(ShouldWait())
        {
            _isWait = true;
        }
    }
    private void CheckTreasureDistance()
    {
        if (treasureTransform == null) return;

        float distToTreasure = Vector2.Distance(transform.position, treasureTransform.position);
        
        // ТЕОРИЯ ИГР: Если скелет ушел слишком далеко от сундука, 
        // стратегия "Погоня" становится невыгодной (риск потерять сундук).
        if (distToTreasure > maxProtectionRadius)
        {
            _isChasingPlayer = false;
            _walkSpeed = patrolSpeed;
            // ВЫКЛЮЧАЕМ ЗНАЧОК здесь (когда сундук слишком далеко)
            if (alertIcon != null) alertIcon.SetActive(false);
            
            Debug.Log("Скелет: Ну нафиг, сундук важнее!");
        }
    }
    private bool ShouldWait()
    {
        bool isOutOfRightBoundary = _isFacingRight && transform.position.x >= _rightBoundaryPosition.x;
        bool isOutOfLeftBoundary = !_isFacingRight && transform.position.x <= _leftBoundaryPosition.x;

        return isOutOfLeftBoundary || isOutOfRightBoundary;
    }

    private void StartWaitTimer()
    {
        _waitTime -= Time.deltaTime;
        if(_waitTime < 0f)
        {
            _isWait = false;
            _waitTime = timeToWait;
            _isWait = false;
            Flip();

        }
    }
    
    private void StartChasingTimer()
    {
        _chaseTime -=Time.deltaTime;
        if(_chaseTime < 0f)
        {
            _isChasingPlayer = false;
            _chaseTime = timeToChase;
            _walkSpeed = patrolSpeed;

            if (alertIcon != null) alertIcon.SetActive(false); // Прячем знак

        }
    }
    private void FixedUpdate()
    {
        _nextPoint = Vector2.right * _walkSpeed * Time.fixedDeltaTime;
        
        if(_isChasingPlayer && Mathf.Abs(DistanceToPlayer()) < minDistanceToPlayer)
        {
            return;
        }

        if (_isChasingPlayer)
        {
            ChasePlayer();
        }

        if (!_isWait && !_isChasingPlayer)
        {
           Patrol();
        }
        
    }

    private void Patrol()
    {
        float direction = _isFacingRight ? 1f : -1f;
        // Устанавливаем горизонтальную скорость, сохраняя текущую вертикальную (падение)
        _rb.linearVelocity = new Vector2(direction * patrolSpeed, _rb.linearVelocityY);
    }
    private void ChasePlayer()
    {
        float distance = DistanceToPlayer();
        float direction = distance > 0 ? 1f : -1f;

        // Поворот "лица" к игроку
        if (direction > 0 && !_isFacingRight) Flip();
        else if (direction < 0 && _isFacingRight) Flip();

        // Движение к игроку
        _rb.linearVelocity = new Vector2(direction * chasingSpeed, _rb.linearVelocityY);
    }

    private float DistanceToPlayer()
    {
        return _playerTransform.position.x - transform.position.x;
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(_leftBoundaryPosition, _rightBoundaryPosition);
        
        if (treasureTransform != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(treasureTransform.position, maxProtectionRadius);
        }
    }

    void Flip()
    {
        _isFacingRight = !_isFacingRight;
        Vector3 playerScale = transform.localScale;
        playerScale.x = playerScale.x * (-1);
        transform.localScale = playerScale;
    }
}
