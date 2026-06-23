using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class NetworkBehaviourSingleton<Class> : NetworkBehaviour where Class : NetworkBehaviour
{
    static Class instance;
    public static Class Instance => instance;

    virtual protected void Awake()
    {
        if(instance && instance != this)
        {
            Destroy(this);
            return;
        }
        else instance = this as Class;
        DontDestroyOnLoad(this);

    }
}
