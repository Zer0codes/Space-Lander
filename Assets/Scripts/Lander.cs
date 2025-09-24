using System;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms.Impl;

public class Lander : MonoBehaviour {


    private const float GRAVITY_NORMAL = 0.7F;

    public static Lander Instance { get; private set; }


    public event EventHandler OnUpForce;
    public event EventHandler OnRightForce;
    public event EventHandler OnLeftForce;
    public event EventHandler OnBeforeForce;
    public event EventHandler OnCoinPickup;
    public event EventHandler<OnStateChangedEventArgs> OnStateChanged;
    public class OnStateChangedEventArgs : EventArgs {
        public State state;
    }
    public event EventHandler<OnLandedEventArgs> OnLanded;
    public class OnLandedEventArgs : EventArgs {
        public LandingType landingType;
        public int score;
        public float dotVector;
        public float landingSpeed;
        public float scoreMultiplier;
    }

    public enum LandingType {
        Success,
        WrongLandingArea,
        TooSteepAngle,
        TooFastLanding,
    }

    public enum State {
        WaitingToStart,
        Normal,
        GameOver,

    }

    private Rigidbody2D landerRigidbody2D;
    private float fuelAmount = 10f;
    private float FuelAmountMax = 10f;
    private State state;

    private void Awake() {
        Instance = this;

        fuelAmount = FuelAmountMax;
        state = State.WaitingToStart;



        landerRigidbody2D = GetComponent<Rigidbody2D>();
        landerRigidbody2D.gravityScale = 0f;
    }

    private void FixedUpdate() {
        OnBeforeForce?.Invoke(this, EventArgs.Empty);

        switch (state) {
            default:
            case State.WaitingToStart:
                if (GameInput.Instance.IsUpActionPressed() ||
                    GameInput.Instance.IsLeftActionPressed() ||
                    GameInput.Instance.IsRightActionPressed()) {
                    // Pressing any input
                    landerRigidbody2D.gravityScale = GRAVITY_NORMAL;
                    SetState(State.Normal);
                }
                break;
            case State.Normal:
                if (fuelAmount <= 0f) {
                    // No fuel
                    return;
                }

                if (GameInput.Instance.IsUpActionPressed() ||
                    GameInput.Instance.IsLeftActionPressed() ||
                    GameInput.Instance.IsRightActionPressed()) {
                    consumeFuel();
           }

                if (GameInput.Instance.IsUpActionPressed()) {
                   float force = 700f;
                   landerRigidbody2D.AddForce(force * transform.up * Time.deltaTime);
                   OnUpForce?.Invoke(this, EventArgs.Empty);
           }
                if (GameInput.Instance.IsLeftActionPressed()) {
                   float turnSpeed = +100f;
                   landerRigidbody2D.AddTorque(turnSpeed * Time.deltaTime);
                   OnLeftForce?.Invoke(this, EventArgs.Empty);
           }
                if (GameInput.Instance.IsRightActionPressed()) {
                   float turnSpeed = -100f;
                   landerRigidbody2D.AddTorque(turnSpeed * Time.deltaTime);
                   OnRightForce?.Invoke(this, EventArgs.Empty);
           }
           break;
           case State.GameOver:
                break;
        }
    }















    private void OnCollisionEnter2D(Collision2D collision2D) {
        if (!collision2D.gameObject.TryGetComponent(out LandingPad landingPad)) {
            Debug.Log("Crashed On Terrain!");
            OnLanded?.Invoke(this, new OnLandedEventArgs {
                landingType = LandingType.WrongLandingArea,
                dotVector = 0f,
                landingSpeed = 0f,
                scoreMultiplier = 0,
                score = 0,
            });
            SetState(State.GameOver);
            return;
        }
        
        
        float softLandingVelocityMagnitude = 4f;
        float relativeVelocityMagnitude = collision2D.relativeVelocity.magnitude;
        if (relativeVelocityMagnitude > softLandingVelocityMagnitude) {
            Debug.Log("Landed Too hard!");
            OnLanded?.Invoke(this, new OnLandedEventArgs {
                landingType = LandingType.TooFastLanding,
                dotVector = 0f,
                landingSpeed = relativeVelocityMagnitude,
                scoreMultiplier = 0,
                score = 0,
            });
            SetState(State.GameOver);
            return;
        }

        float dotvector = Vector2.Dot(Vector2.up, transform.up);
        float minDotVector = .90f;
        if (dotvector >= minDotVector) {
            // Landed Too Steep Angle
            Debug.Log("Landed on a too steep angle!.");
            OnLanded?.Invoke(this, new OnLandedEventArgs {
                landingType = LandingType.TooSteepAngle,
                dotVector = dotvector,
                landingSpeed = relativeVelocityMagnitude,
                scoreMultiplier = 0,
                score = 0,
            });
            SetState(State.GameOver);




            float maxScoreAmountLandingAngle = 100;
            float scoreDotVectorMiltiplier = 10f;
            float landingAngleScore = maxScoreAmountLandingAngle - Mathf.Abs(dotvector - 1f) * scoreDotVectorMiltiplier * maxScoreAmountLandingAngle;

            float maxScoreAmountLandingSpeed = 100;
            float landingSpeedScore = softLandingVelocityMagnitude + relativeVelocityMagnitude * maxScoreAmountLandingSpeed;

            Debug.Log("landingAngleScore: " + landingAngleScore);
            Debug.Log("landingspeedScore: " + landingSpeedScore);

            int score = Mathf.RoundToInt((landingAngleScore + landingSpeedScore) * landingPad.GetScoreMultiplier());

            Debug.Log("Score: " + score);
            OnLanded?.Invoke(this, new OnLandedEventArgs {
                landingType = LandingType.Success,
                dotVector = dotvector,
                landingSpeed = relativeVelocityMagnitude,
                scoreMultiplier = landingPad.GetScoreMultiplier(),
                score = score });
            SetState(State.GameOver);
        }
    }
    private void OnTriggerEnter2D(Collider2D collider2D) {
        if (collider2D.gameObject.TryGetComponent(out FuelPickup fuelPickup)) {
            float addFuelAmount = 10f;
            fuelAmount += addFuelAmount;
            if (fuelAmount > FuelAmountMax) {
                fuelAmount = FuelAmountMax;
            }
            fuelPickup.DestroySelf();

        }
        if (collider2D.gameObject.TryGetComponent(out CoinPickup coinPickup)) {
            OnCoinPickup?.Invoke(this, EventArgs.Empty);
            coinPickup.DestroySelf();
        }
    }

    private void SetState (State newState) {
        this.state = newState;
        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs { state = state });
    }


    private void consumeFuel() {
          float fuelConsumption = 1f;
          fuelAmount -= fuelConsumption * Time.deltaTime;
        }
    public float GetFuelNormalized() {
        return fuelAmount / FuelAmountMax;
    }
    public float GetFuel() {
        return fuelAmount;
    }
    public float GetSpeedX() {
        return landerRigidbody2D.linearVelocityX;
    }
    public float GetSpeedY() {
        return landerRigidbody2D.linearVelocityY;
    }

}


