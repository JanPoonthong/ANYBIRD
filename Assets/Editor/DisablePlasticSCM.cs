using UnityEditor;

namespace AnyBirdReal.Editor
{
    /// <summary>
    /// Script to disable the Plastic SCM plugin to prevent initialization errors
    /// </summary>
    [InitializeOnLoad]
    public static class DisablePlasticSCM
    {
        static DisablePlasticSCM()
        {
            // Disable the Plastic SCM plugin to prevent the client.conf error
            EditorPrefs.SetBool("78545557e633ff748938e067b48a7069_PlasticPluginIsEnabled", false);
            
            // Also try to disable it immediately
            EditorApplication.delayCall += () => {
                EditorPrefs.SetBool("78545557e633ff748938e067b48a7069_PlasticPluginIsEnabled", false);
            };
        }
    }
}
