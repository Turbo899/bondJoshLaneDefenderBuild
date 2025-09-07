using JetBrains.Annotations;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static UnityEngine.UI.Image;

public class PlayerInput : MonoBehaviour
{
    public PlayerInput playerInput;
    public InputAction moveAction;
    public InputAction shootAction;
    public InputAction restartAction;
    private bool isTankMoving;
    public Rigidbody2D playerTank;
    public Rigidbody2D bullet;
    public Transform fireBullet;
    public float speed;
    private float tankDirection;
    public BlastController blastController;
    public Rigidbody2D bulletClone;
    public AudioSource audioSource;
    public AudioClip shootSFX;
    public AudioClip hitClip;
    public AudioClip damageClip;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerTank = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();

        moveAction = InputSystem.actions.FindAction("Move");
        shootAction = InputSystem.actions.FindAction("Shoot");
        restartAction = InputSystem.actions.FindAction("Restart");

        moveAction.started += MoveAction_started;
        moveAction.canceled += MoveAction_canceled;
        shootAction.started += ShootAction_started;
        restartAction.started += RestartAction_started;
    }

    private void RestartAction_started(InputAction.CallbackContext obj)
    {
        //SceneManager.LoadScene(0);
        //Restart worked but caused other issues, game worked fine without it
    }

    private void ShootAction_started(InputAction.CallbackContext context)
    {
        StartCoroutine(Shoot());
    }

    IEnumerator Shoot()
    {
        audioSource.PlayOneShot(shootSFX);
        blastController.BlastAppear();
        Instantiate(bullet, fireBullet.position, transform.rotation);
        yield return new WaitForSeconds(0.1f);
        blastController.BlastDisappear();
    }

    public void PlayHitClip()
    {
        audioSource.PlayOneShot(hitClip);
    }

    public void PlayDamageClip()
    {
        audioSource.PlayOneShot(damageClip);
    }

    private void MoveAction_started(InputAction.CallbackContext obj)
    {
        isTankMoving = true;
    }

    private void MoveAction_canceled(InputAction.CallbackContext obj)
    {
        isTankMoving = false;
    }

    // Update is called once per frame
    void Update()
    {
        tankDirection = moveAction.ReadValue<float>();
    }

    public void FixedUpdate()
    {
        if (isTankMoving == true)
        {
            playerTank.linearVelocity = new Vector2(0, tankDirection * speed);
        }
        else
        {
            playerTank.linearVelocity = Vector2.zero;
        }
    }
}