using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.XR.Management;
using UnityEngine;
using UnityEngine.XR.Management;

// Stops a build that would quietly come out as a flat 2D app.
//
// Quest only starts an app in VR when the Oculus loader is enabled for Android in the project's XR settings. Without it Unity
// still builds happily (a small APK without the Oculus runtime and without the VR entries in the manifest) and the game opens
// as a window instead of VR. The settings live in Assets/XR and are registered in ProjectSettings/EditorBuildSettings.asset; this
// check fails the build with a clear message if either one is missing, instead of shipping a 2D app.
internal class XRBuildGuard : IPreprocessBuildWithReport
{
    public int callbackOrder => -10000;

    public void OnPreprocessBuild(BuildReport report)
    {
        if (report.summary.platform != BuildTarget.Android) return;

        EditorBuildSettings.TryGetConfigObject("com.unity.xr.management.loader_settings", out XRGeneralSettingsPerBuildTarget perTarget);
        XRManagerSettings manager = perTarget != null ? perTarget.ManagerSettingsForBuildTarget(BuildTargetGroup.Android) : null;

        bool oculusEnabled = false;
        if (manager != null)
            foreach (XRLoader loader in manager.activeLoaders)
                if (loader != null && loader.GetType().Name == "OculusLoader") oculusEnabled = true;

        if (!oculusEnabled)
        {
            throw new BuildFailedException(
                "VR IS NOT SET UP: the Oculus loader is not enabled for Android, so this would build as a flat 2D app. " +
                "Check that Assets/XR (XRGeneralSettingsPerBuildTarget.asset, Loaders/OculusLoader.asset, Settings/OculusSettings.asset) " +
                "and ProjectSettings/EditorBuildSettings.asset were uploaded together with the rest of the project.");
        }

        Debug.Log("XR check passed: the Oculus loader is enabled for Android.");
    }
}
