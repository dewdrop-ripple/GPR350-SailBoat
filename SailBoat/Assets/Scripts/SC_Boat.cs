using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


// Made primarily by Jordan, input system edited by logan

public class Boat : MonoBehaviour
{
    [SerializeField] private GameObject mBase, mSail;

    private BoxCollider mCollider;
    private Rigidbody mRigidbody;

    [SerializeField] private int mPointsAcross = 2;
    [SerializeField] private int mPointsAlong = 4;
    private Vector3[] mHullPoints;
    private Ocean mOcean;

    [SerializeField] private List<ForceGenerator> mForces;

    // Input
    private PlayerInput mPlayerInput;
    private InputAction mBoatCW, mBoatCCW, mSailCW, mSailCCW;

    [SerializeField] private Camera mPlayerCamera;

    [SerializeField] private float mBoatTurnSpeed = .05f;

    [SerializeField] private List<bool> mGateList = new List<bool>();

    private WinScreen mWinCanvas;
    [SerializeField] private string mWinText;

    private float mTimeElapsed = 0;


    // ----------------------------
    // BASIC DATA

    private void Start()
    {
        mCollider = GetComponentInChildren<BoxCollider>();
        mRigidbody = GetComponent<Rigidbody>();

        mHullPoints = new Vector3[mPointsAcross * mPointsAlong];
        mOcean = FindAnyObjectByType<Ocean>();

        mPlayerInput = GetComponent<PlayerInput>();
        var actions = mPlayerInput.actions;

        mBoatCW = actions.FindAction("RotateBoatCW", throwIfNotFound: true);
        mBoatCCW = actions.FindAction("RotateBoatCCW", throwIfNotFound: true);
        mSailCW = actions.FindAction("RotateSailCW", throwIfNotFound: true);
        mSailCCW = actions.FindAction("RotateSailCCW", throwIfNotFound: true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Gate[] temp = FindObjectsByType<Gate>();
        for (int i = 0; i < temp.Length; i++) { mGateList.Add(false); }

        mWinCanvas = FindAnyObjectByType<WinScreen>();
    }

    private void Update()
    {
        mTimeElapsed += Time.deltaTime;
    }

    private void FixedUpdate()
    {
        HandlePlayerInput();
        UpdateHullPoints();

        for (int i = 0; i < mForces.Count; i++)
        {
            mForces[i].GenerateForce(this);
        }
    }


    // ----------------------------
    // MOVEMENT

    private void HandlePlayerInput()
    {
        // Boat
        float boatRotation = 0; 

        if (mBoatCW.IsPressed()) { boatRotation++; }
        if (mBoatCCW.IsPressed()) { boatRotation--; }

        transform.Rotate(0, boatRotation * mBoatTurnSpeed, 0);

        // Sail
        float sailRotation = 0;

        if (mSailCW.IsPressed()) { sailRotation++; }
        if (mSailCCW.IsPressed()) { sailRotation--; }

        mSail.transform.Rotate(0, sailRotation * mBoatTurnSpeed, 0);

        mPlayerCamera.transform.rotation = Quaternion.LookRotation((transform.position + new Vector3(0, 3, 0)) - mPlayerCamera.transform.position);
    }



    // ----------------------------
    // MATH

    public void AddForce(Vector3 force)
    {
        mRigidbody.AddForce(force, ForceMode.Force);  
    }

    public void AddTorque(Vector3 force)
    {
        mRigidbody.AddTorque(force);
    }

    public void AddForceAtPoint(Vector3 force, Vector3 worldPoint)
    {
        mRigidbody.AddForceAtPosition(force, worldPoint, ForceMode.Force);
    }

    // ----------------------------
    // DATA

    // Center of each grid cell on the bottom face of the hull, in world space
    private void UpdateHullPoints()
    {
        int index = 0;
        for (int x = 0; x < mPointsAcross; x++)
        {
            for (int z = 0; z < mPointsAlong; z++)
            {
                // Center of this cell, from -0.5 to 0.5 across the box (the collider's local space)
                float across = (x + 0.5f) / mPointsAcross - 0.5f;
                float along = (z + 0.5f) / mPointsAlong - 0.5f;
                float bottom = -0.5f;

                Vector3 local = mCollider.center + Vector3.Scale(new Vector3(across, bottom, along), mCollider.size);
                mHullPoints[index] = mCollider.transform.TransformPoint(local);
                index++;
            }
        }
    }

    // Scene view only: blue hull points are underwater, red are above it
    private void OnDrawGizmos()
    {
        if (mHullPoints == null || mOcean == null) { return; }

        foreach (Vector3 point in mHullPoints)
        {
            if (mOcean.GetDepth(point) > 0) { Gizmos.color = Color.blue; }
            else { Gizmos.color = Color.red; }

            Gizmos.DrawSphere(point, 0.5f);
        }
    }

    // ----------------------------
    // UTILITY

    public Vector3 GetLinearVelocity() { return mRigidbody.linearVelocity; }
    public Vector3 GetAngularVelocity() { return mRigidbody.angularVelocity; }

    public Vector3 GetConstantAcceleration() { return Physics.gravity; }

    public float GetMass() { return mRigidbody.mass; }

    public float GetLinearDamping() { return mRigidbody.linearDamping; }
    public float GetAngularDamping() { return mRigidbody.angularDamping; }

    public Quaternion GetBaseRotation() { return mBase.transform.rotation; }
    public Quaternion GetSailRoatation() { return mSail.transform.rotation; }

    public Vector3 GetInertiaTensor() { return mRigidbody.inertiaTensor; }

    public float GetVolume() { return mCollider.transform.lossyScale.x * mCollider.transform.lossyScale.y * mCollider.transform.lossyScale.z; }

    public Vector3 GetForwardVector() { return transform.forward; }
    public Vector3 GetSailNormal() 
    {
        float r = Vector3.Dot(transform.forward, mSail.transform.right);
        float l = Vector3.Dot(transform.forward, mSail.transform.right * -1);

        if (r > l)
        {
            return mSail.transform.right;
        }

        return mSail.transform.right * -1;
    } 

    public Vector3 GetPointVelocity(Vector3 worldPoint) { return mRigidbody.GetPointVelocity(worldPoint); }
    public BoxCollider GetHullCollider() { return mCollider; }
    public Vector3[] GetHullPoints() { return mHullPoints; }
    public Vector3 GetHullSize() { return Vector3.Scale(mCollider.size, mCollider.transform.lossyScale); }
    public float GetPointArea() { return GetHullSize().x * GetHullSize().z / mHullPoints.Length; }


    // ----------------------------
    // GATES

    private void OnTriggerEnter(Collider other)
    {
        Gate gate = other.GetComponent<Gate>();
        if (!gate) { return; }
        PassGate(gate);
    }

    private bool AllGatesCleared()
    {
        foreach (bool t in mGateList) { if (!t) return false; }
        return true;
    }

    public void PassGate(Gate gate)
    {
        mGateList[gate.mGateNumber] = true;

        if (gate.mIsStart && AllGatesCleared() && !(mWinCanvas.IsEnabled()))
        {
            mWinCanvas.SetText(mWinText);
            mWinCanvas.Enable();

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public float GetElapsedTime() { return mTimeElapsed; }
}
