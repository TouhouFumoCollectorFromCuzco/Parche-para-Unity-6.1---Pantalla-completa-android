using UnityEngine;

public class ImmersiveModeController : MonoBehaviour
{
    //para cuando la app o juego se muestre en la pantalla
    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus)
        {
            SetImmersiveMode();
        }
    }

    //configuracion del modo inmersivo (esta tonteria es facil en flutter, no se porque unity complica las cosas)
    private void SetImmersiveMode()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        {
            using (var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                using (var window = activity.Call<AndroidJavaObject>("getWindow"))
                {
                    using (var decorView = window.Call<AndroidJavaObject>("getDecorView"))
                    {
                        const int uiOptions =
                            (int)0x00000001 | // SYSTEM_UI_FLAG_VISIBLE
                            (int)0x00000002 | // SYSTEM_UI_FLAG_LOW_PROFILE
                            (int)0x00000004 | // SYSTEM_UI_FLAG_HIDE_NAVIGATION
                            (int)0x00000100 | // SYSTEM_UI_FLAG_FULLSCREEN
                            (int)0x00000800 | // SYSTEM_UI_FLAG_IMMERSIVE
                            (int)0x00001000;  // SYSTEM_UI_FLAG_IMMERSIVE_STICKY

                        decorView.Call("setSystemUiVisibility", uiOptions);
                    }
                }
            }
        }
#endif
    }
    //si funciona botame tu gaaaaaa
    //-codigo lagarto
}
