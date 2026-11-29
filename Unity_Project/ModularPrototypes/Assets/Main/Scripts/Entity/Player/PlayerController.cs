using UnityEngine;

namespace ModularPrototypes.Entity.Player
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Debug Variables")]
        [SerializeField] private float _speed;
        [SerializeField] private Vector3 _movementVector;

        [Header("Movement Attributes")]
        [SerializeField] private float _walkSpeed;
        [SerializeField] private float _sprintSpeed;
        [SerializeField] private int _horizontal = 0;
        [SerializeField] private int _vertical = 0;

        // Update is called once per frame
        void Update()
        {
            HandleKeyStrokes();
            Move();
        }

        private void HandleKeyStrokes()
        {
            HandleSprintAction();
            HandleMovementPressAction();
            HandleMovementReleaseAction();
        }

        private void HandleSprintAction()
        {
            _speed = Input.GetKey(KeyCode.LeftShift) ? _sprintSpeed : _walkSpeed;
        }

        private void HandleMovementPressAction()
        {
            

            if (Input.GetKeyDown(KeyCode.W))
            {
                _vertical++;
            }

            if (Input.GetKeyDown(KeyCode.S))
            {
                _vertical--;
            }

            if (Input.GetKeyDown(KeyCode.A))
            {
                _horizontal--;
            }

            if (Input.GetKeyDown(KeyCode.D))
            {
                _horizontal++;
            }
        }

        private void HandleMovementReleaseAction()
        {
            if (Input.GetKeyUp(KeyCode.W))
            {
                _vertical--;
            }

            if (Input.GetKeyUp(KeyCode.S))
            {
                _vertical++;
            }

            if (Input.GetKeyUp(KeyCode.A))
            {
                _horizontal++;
            }

            if (Input.GetKeyUp(KeyCode.D))
            {
                _horizontal--;
            }
        }

        private void Move()
        {
            _movementVector = new Vector3(_horizontal, 0f, _vertical).normalized; // Normalize to ensure consistent movement speed in all directions

            transform.position += _speed * Time.deltaTime * _movementVector;
        }
    }
}
