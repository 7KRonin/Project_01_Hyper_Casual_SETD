using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputHandler : MonoBehaviour
{
    public event Action OnTap;

    public void TapFromButton()
    {
        OnTap?.Invoke();
    }
}