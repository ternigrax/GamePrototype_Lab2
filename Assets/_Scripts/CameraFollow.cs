using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float distance = 10.0f; // Расстояние до игрока
    public float sensitivity = 3.0f; // Чувствительность мышки
    public float smoothSpeed = 0.125f;

    private float currentX = 0.0f; // Вращение по горизонтали
    private Vector3 currentVelocity;

    void Start()
    {
        // Скрываем курсор, чтобы он не мешал (нажми Esc в игре, чтобы вернуть его)
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Считываем движение мышки
        currentX += Input.GetAxis("Mouse X") * sensitivity;

        // Вычисляем позицию камеры по кругу вокруг игрока
        Quaternion rotation = Quaternion.Euler(30, currentX, 0); // 30 — угол наклона камеры вниз
        Vector3 direction = new Vector3(0, 0, -distance);
        Vector3 targetPosition = target.position + rotation * direction;

        // Плавное перемещение
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref currentVelocity, smoothSpeed);

        // Камера всегда смотрит на игрока
        transform.LookAt(target.position + Vector3.up * 1.5f);
    }
}