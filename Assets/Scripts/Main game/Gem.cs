using System;
using UnityEngine;

public class Gem : MonoBehaviour
{
    public GemType Type;

    public int x;
    public int y;

    private bool needsPositionChange = false;
    private Vector2 desiredPosition;
    [SerializeField] private float speed = 3f;

    public bool IsMoving = false;

    [SerializeField] private GameObject particleSystem;
    [SerializeField] private Color color;

    public void SetGemPosition(Vector2 neededPos, bool setPosXFast)
    {

        needsPositionChange = true;

        if (setPosXFast)
        {
            transform.position = new Vector2(neededPos.x, transform.position.y);
        }

        desiredPosition = neededPos;

        IsMoving = true;
    }

    public void SpawnVFX()
    {
        ParticleSystem system = Instantiate(particleSystem, transform.position, Quaternion.identity).GetComponent<ParticleSystem>();
        system.startColor = color; 
    }

    public void PlaySFX()
    {
        AudioManager.Instance.PlaySound("Match");
    }

    private void Update()
    {
        if (!needsPositionChange) 
            return;

        transform.position = Vector2.MoveTowards(transform.position, desiredPosition, speed * Time.deltaTime);
        if (Vector2.Distance(transform.position, desiredPosition) < 0.1f)
        {
            transform.position = desiredPosition;
            needsPositionChange = false;

            IsMoving = false;
        }
    }
}


public enum GemType
{
    Red, 
    Green, 
    Blue,
    Yellow,
    Purple,
    Pink,
    None
}