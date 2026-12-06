using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public interface IPrototype
{
    IPrototype ShallowClone();
    IPrototype DeepClone();
}

public interface ICopy
{
    public ICopy Copy(Transform parent);
}
