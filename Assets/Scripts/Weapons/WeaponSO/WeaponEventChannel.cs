using UnityEngine;
using UnityEngine.Events;

// WeaponEventChannel.cs
[CreateAssetMenu(menuName = "Events/Weapon Event Channel")]
public class WeaponEventChannel : ScriptableObject
{
    // These are UnityActions - think of them as lists of methods to call
    public UnityAction<WeaponData> OnWeaponPickedUp;
    public UnityAction<WeaponData> OnWeaponFired;
    public UnityAction<WeaponData> OnWeaponReloaded;
    public UnityAction<WeaponData> OnWeaponEmpty;
    public UnityAction<WeaponData> OnWeaponReloadStarted;
    public UnityAction<WeaponData, float> OnWeaponReloadProgress;

    // Methods to "raise" the event (trigger all listeners)
    public void RaiseWeaponPickedUp(WeaponData weapon)
    {
        OnWeaponPickedUp?.Invoke(weapon); // ?. checks if anyone is listening
    }

    public void RaiseWeaponFired(WeaponData weapon)
    {
        OnWeaponFired?.Invoke(weapon);
    }

    public void RaiseWeaponReloaded(WeaponData weapon)
    {
        OnWeaponReloaded?.Invoke(weapon);
    }

    public void RaiseWeaponEmpty(WeaponData weapon)
    {
        OnWeaponEmpty?.Invoke(weapon);
    }

    public void RaiseWeaponReloadStarted(WeaponData weapon)
    {
        OnWeaponReloadStarted?.Invoke(weapon);
    }

    public void RaiseWeaponReloadProgress(WeaponData weapon, float progress)
    {
        OnWeaponReloadProgress?.Invoke(weapon, progress);
    }
}
