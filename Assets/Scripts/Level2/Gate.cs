using System.Collections;
using UnityEngine;

// Solid door that sinks into the ground when opened.
public class Gate : MonoBehaviour
{
    public float openDistance = 5f;
    public float openSpeed = 4f;

    public bool IsOpen { get; private set; }

    public void Open()
    {
        if (IsOpen) return;
        IsOpen = true;
        StartCoroutine(Slide());
    }

    IEnumerator Slide()
    {
        Vector3 target = transform.position + Vector3.down * openDistance;
        while (transform.position != target)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, openSpeed * Time.deltaTime);
            yield return null;
        }
        gameObject.SetActive(false);
    }
}
