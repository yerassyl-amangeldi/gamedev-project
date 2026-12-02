using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

[RequireComponent(typeof(Rigidbody))]
public class Movement : MonoBehaviour
{
    public Animator gateAnimator;
    public PlayerStats stats;
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI messageText;

    private Rigidbody rb;
    private Shooter shooter;
    private Vector2 move;
    private bool fireHeld;
    private PlayerInput playerInput;
    private bool onGround;
    private int coins;
    private int totalCoins;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        shooter = GetComponent<Shooter>();
        playerInput = GetComponent<PlayerInput>();

        Time.timeScale = 1f;
        totalCoins = GameObject.FindGameObjectsWithTag("Coin").Length;
        if (coinText != null) coinText.text = "SCORE " + coins;
        if (messageText != null) messageText.text = "";
    }

    public void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();
        if (shooter == null) shooter = GetComponent<Shooter>();
        if (shooter != null) shooter.SetAim(move);
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed && onGround && rb != null)
        {
            rb.AddForce(Vector3.up * stats.jumpForce);
            onGround = false;
            SoundManager.Play(Sound.Jump);
        }
    }

    public void OnFire(InputValue value)
    {
        fireHeld = value.isPressed;
    }

    private void Update()
    {
        bool firePressed = Time.timeScale > 0f && playerInput != null && playerInput.actions["Fire"].IsPressed();
        if (firePressed && shooter != null) shooter.Shoot();

        if (transform.position.y < -10f) Restart();
    }

    private void FixedUpdate()
    {
        if (rb == null) return;
        rb.linearVelocity = new Vector3(move.x * stats.speed, rb.linearVelocity.y, move.y * stats.speed);
        onGround = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            Destroy(other.gameObject);
            coins++;
            if (coinText != null) coinText.text = "SCORE " + coins;
            SoundManager.Play(Sound.Pickup);
            EffectManager.Play(Effect.Pickup, other.transform.position);
        }

        if (other.CompareTag("Exit"))
        {
            if (gateAnimator != null && gateAnimator.GetBool("Open"))
            {
                SoundManager.Play(Sound.Win);
                SaveSystem.CompleteLevel(SceneManager.GetActiveScene().buildIndex, coins);
                int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

                if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
                {
                    SceneManager.LoadScene(nextSceneIndex);
                }
                else
                {
                    Debug.LogWarning("Next level is not added to Build Settings!");
                }

            }
            else
            {
                if (messageText != null) messageText.text = "Survive until the gate opens!";
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Exit") && Time.timeScale > 0f && messageText != null)
            messageText.text = "";
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy")) Restart();

        if (collision.relativeVelocity.y > 4f && collision.GetContact(0).normal.y > 0.5f)
            EffectManager.Play(Effect.Land, collision.GetContact(0).point);
    }

    private void OnCollisionStay(Collision collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                onGround = true;
                return;
            }
        }
    }

    private void Restart()
    {
        SoundManager.Play(Sound.Lose);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
