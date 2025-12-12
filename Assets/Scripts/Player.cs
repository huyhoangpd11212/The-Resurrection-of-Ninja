using UnityEngine;
using UnityEngine.InputSystem;

namespace Game
{
public class Player : MonoBehaviour
{
}

public class PlayerHealth : MonoBehaviour
{
	[SerializeField] private float maxHealth = 100f;
	[SerializeField] private float currentHealth = 100f;

	private bool isDead;

	private void Awake()
	{
		currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
	}

	public void TakeDamage(float amount)
	{
		if (amount <= 0f || isDead)
			return;

		currentHealth = Mathf.Max(currentHealth - amount, 0f);

		if (currentHealth <= 0f)
			HandleDeath();
	}

	public void Heal(float amount)
	{
		if (amount <= 0f || isDead)
			return;

		currentHealth = Mathf.Clamp(currentHealth + amount, 0f, maxHealth);
	}

	private void HandleDeath()
	{
		if (isDead)
			return;

		isDead = true;
		Debug.Log("hết máu");
	}
}

public class PlayerCtrl : MonoBehaviour
{
	[SerializeField] private float moveSpeed = 5f;
	[SerializeField] private InputActionReference moveActionReference;

	private InputAction moveAction;
	private Vector2 moveInput;
	private float lastLogTime;

	private void OnEnable()
	{
		moveAction = moveActionReference != null ? moveActionReference.action : null;

		if (moveAction != null)
		{
			moveAction.Enable();
			moveAction.performed += OnMove;
			moveAction.canceled += OnMove;
		}
		else
		{
			Debug.LogWarning("PlayerCtrl missing move action reference to PlayerController/PlayerMoving.");
		}
	}

	private void OnDisable()
	{
		if (moveAction != null)
		{
			moveAction.performed -= OnMove;
			moveAction.canceled -= OnMove;
			moveAction.Disable();
		}
	}

	private void Update()
	{
		// Log current input vector each frame for debugging
		if (Time.time - lastLogTime > 0.5f)
		{
			Debug.Log($"MoveInput: {moveInput}");
			lastLogTime = Time.time;
		}

		Move(moveInput);
	}

	private void OnMove(InputAction.CallbackContext context)
	{
		moveInput = context.ReadValue<Vector2>();
		Debug.Log($"OnMove performed: {moveInput}");
	}

	private void Move(Vector2 input)
	{
		Vector3 direction = new Vector3(input.x, input.y, 0f);
		if (direction.sqrMagnitude > 0f && moveAction == null)
		{
			Debug.LogWarning("Có input nhưng moveAction null. Kiểm tra gán InputActionReference/PlayerInput.");
		}
		else if (direction.sqrMagnitude == 0f && moveAction != null && moveAction.enabled)
		{
			// Note: zero vector means không bấm phím hoặc bindings chưa đúng.
		}
		transform.position += direction * moveSpeed * Time.deltaTime;
	}
}
}
