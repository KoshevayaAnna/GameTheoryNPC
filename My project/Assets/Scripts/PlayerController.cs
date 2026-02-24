using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    [SerializeField] private float speedx = 1.5f;
    [SerializeField] private Animator animator;
    private float _horizontal = 0f;
    private bool _isGround = false;
    private bool _isJump = false;
    private bool _isFinish = false;
    private bool _isLevelArm =  false;

    private bool _isFacingRight = true;
    Rigidbody2D _rb;
    const float speedXMultiplier = 50f;
    private Finish _finish;
    private LevelArm _levelArm;



    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _finish = GameObject.FindGameObjectWithTag("Finish").GetComponent<Finish>();
        _levelArm = Object.FindFirstObjectByType<LevelArm>();
    }

    void Update()
    {
        _horizontal = Input.GetAxis("Horizontal");
        animator.SetFloat("speedX", Mathf.Abs(_horizontal));
        if(Input.GetKey(KeyCode.W)&& _isGround)
        {
            _isJump = true;
        }
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (_isFinish)
            {
               _finish.FinishLevel(); 
            }
            if (_isLevelArm)
            {
               _levelArm.ActivateLevelArm(); 
            }
            
        }

    }
    void FixedUpdate()
    {
        _rb.linearVelocity = new Vector2(_horizontal * speedx * speedXMultiplier * Time.fixedDeltaTime, _rb.linearVelocityY);
        if (_isJump)
        {
            _rb.AddForce(new Vector2(0f, 500f)); 
            _isGround = false;
            _isJump = false;
        }
        
        if(_horizontal > 0f && !_isFacingRight)
        {
            Flip();
        }
        else if(_horizontal< 0f && _isFacingRight)
        {
            Flip();
        }

    }

    void Flip()
    {
        _isFacingRight = !_isFacingRight;
        Vector3 playerScale = transform.localScale;
        playerScale.x = playerScale.x * (-1);
        transform.localScale = playerScale;
    }


    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            
            _isGround = true;
        }

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        LevelArm levelArmTemp = other.GetComponent<LevelArm>();
        if (other.CompareTag("Finish"))
        {
            Debug.Log("Finish Enter");
            _isFinish = true;
        }
        if (levelArmTemp != null)
        {
            _isLevelArm = true;
            Debug.Log("LevelArm Enter");

        }
    }


    private void OnTriggerExit2D(Collider2D other)
    {
        LevelArm levelArmTemp = other.GetComponent<LevelArm>();
        if (other.CompareTag("Finish"))
        {   Debug.Log("Finish Exit");
            _isFinish = false;
        }
        if (levelArmTemp != null)
        {
            _isLevelArm = false;
            Debug.Log("LevelArm Exit");
        }
    }



}
