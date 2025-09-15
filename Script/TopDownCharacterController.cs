using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Cainos.PixelArtTopDown_Basic
{
    public class TopDownCharacterController : MonoBehaviour
    {
        public float speed;
        public float dashMultiplier = 3f;   // Pengali kecepatan saat dash
        public float dashDuration = 0.2f;   // Durasi dash dalam detik
        public float doubleTapTime = 0.4f;  // Waktu maksimal antara dua ketukan untuk dianggap double tap

        private Animator animator;
        private float lastKeyPressTime;     // Waktu terakhir tombol ditekan
        private KeyCode lastKeyPressed;     // Tombol terakhir yang ditekan
        private bool isDashing = false;     // Status dash
        private float dashTimeLeft;         // Sisa waktu dash
        private Vector2 dashDirection;      // Arah dash

        private void Start()
        {
            animator = GetComponent<Animator>();
            lastKeyPressTime = 0f;
            lastKeyPressed = KeyCode.None;
        }


        private void Update()
        {
            // Mengatur pergerakan horizontal
            Vector2 dir = Vector2.zero;
            
            // Cek input WASD dan deteksi double tap
            CheckKeyInput(KeyCode.A, ref dir.x, -1, 3);
            CheckKeyInput(KeyCode.D, ref dir.x, 1, 2);
            CheckKeyInput(KeyCode.W, ref dir.y, 1, 1);
            CheckKeyInput(KeyCode.S, ref dir.y, -1, 0);

            dir.Normalize();
            animator.SetBool("IsMoving", dir.magnitude > 0);

            // Mengatur kecepatan berdasarkan status dash
            float currentSpeed = speed;
            
            // Update dash jika sedang dalam keadaan dash
            if (isDashing)
            {
                dashTimeLeft -= Time.deltaTime;
                if (dashTimeLeft <= 0)
                {
                    // Dash selesai
                    isDashing = false;
                }
                else
                {
                    // Gunakan arah dash dan kecepatan dash
                    dir = dashDirection;
                    currentSpeed = speed * dashMultiplier;
                }
            }

            // Terapkan kecepatan ke Rigidbody2D
            GetComponent<Rigidbody2D>().linearVelocity = currentSpeed * dir;
        }
        
        // Metode untuk memeriksa input tombol dan mendeteksi double tap
        private void CheckKeyInput(KeyCode key, ref float dirValue, float setValue, int directionValue)
        {
            if (Input.GetKeyDown(key))
            {
                float timeSinceLastPress = Time.time - lastKeyPressTime;
                
                // Cek apakah ini double tap dari tombol yang sama
                if (timeSinceLastPress <= doubleTapTime && lastKeyPressed == key && !isDashing)
                {
                    // Mulai dash
                    StartDash(key);
                }
                
                // Simpan waktu dan tombol yang ditekan
                lastKeyPressTime = Time.time;
                lastKeyPressed = key;
            }
            
            // Set nilai arah jika tombol ditekan (untuk pergerakan normal)
            if (Input.GetKey(key))
            {
                dirValue = setValue;
                animator.SetInteger("Direction", directionValue);
            }
        }
        
        // Metode untuk memulai dash
        private void StartDash(KeyCode key)
        {
            isDashing = true;
            dashTimeLeft = dashDuration;
            
            // Tentukan arah dash berdasarkan tombol yang ditekan
            dashDirection = Vector2.zero;
            
            switch (key)
            {
                case KeyCode.A:
                    dashDirection.x = -1;
                    break;
                case KeyCode.D:
                    dashDirection.x = 1;
                    break;
                case KeyCode.W:
                    dashDirection.y = 1;
                    break;
                case KeyCode.S:
                    dashDirection.y = -1;
                    break;
            }
            
            dashDirection.Normalize();
        }
        }
    }

