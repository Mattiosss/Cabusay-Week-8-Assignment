using UnityEngine;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public float laneOffset = 2f;
    public float laneSwitchSpeed = 10f;
    public float jumpHeight = 2f;
    public float jumpDuration = 0.6f;

    private int currentLane = 1; 
    private bool isJumping = false;
    private float jumpTimer = 0f;
    private Vector3 startPos;

    public float HP = 100f;
    private float maxHP = 100f;

    public TextMeshProUGUI hpText;

    void Start()
    {
        startPos = transform.position;
        UpdateHPUI();
        InvokeRepeating(nameof(RegenerateHP), 1f, 1f);
    }

    void Update()
    {
        HandleInput();
        HandleJump();
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
            currentLane = Mathf.Max(0, currentLane - 1);
        if (Input.GetKeyDown(KeyCode.RightArrow))
            currentLane = Mathf.Min(2, currentLane + 1);
        if (Input.GetKeyDown(KeyCode.Space) && !isJumping)
            StartJump();
    }

    void HandleJump()
    {
        if (isJumping)
        {
            jumpTimer += Time.deltaTime;
            float t = jumpTimer / jumpDuration;
            float height = Mathf.Sin(Mathf.PI * t) * jumpHeight;
            Vector3 pos = startPos;
            pos.y += height; 
            pos.x = (currentLane - 1) * laneOffset;
            transform.position = pos;

            if (jumpTimer >= jumpDuration)
            {
                isJumping = false;
                transform.position = new Vector3((currentLane - 1) * laneOffset, startPos.y, startPos.z);
            }
        }
        else
        {
            Vector3 target = new Vector3((currentLane - 1) * laneOffset, startPos.y, startPos.z);
            transform.position = Vector3.Lerp(transform.position, target, Time.deltaTime * laneSwitchSpeed);
        }
    }

    void StartJump()
    {
        isJumping = true;
        jumpTimer = 0f;
    }

    public void TakeDamage(float dmg)
    {
        HP -= dmg;
        HP = Mathf.Max(HP, 0);
        UpdateHPUI();
    }

    void RegenerateHP()
    {
        HP = Mathf.Min(maxHP, HP + 1);
        UpdateHPUI();
    }

    void UpdateHPUI()
    {
        if (hpText != null)
            hpText.text = $"Health: {Mathf.RoundToInt(HP)} / {Mathf.RoundToInt(maxHP)}";
    }
}
