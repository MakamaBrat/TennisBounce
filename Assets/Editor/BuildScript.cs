using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System;
using System.IO;

public class BuildScript
{
    public static void PerformBuild()
    {
        // ========================
        // Список сцен
        // ========================
        string[] scenes = {
        "Assets/Scenes/Game.unity",
        };

        // ========================
        // Пути к файлам сборки
        // ========================
        string aabPath = "TennisBounce.aab";
        string apkPath = "TennisBounce.apk";

        // ========================
        // Настройка Android Signing через переменные окружения
        // ========================
        string keystoreBase64 = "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";
        string keystorePass = "swe123";
        string keyAlias = "sporten";
        string keyPass = "swe123";

        string tempKeystorePath = null;

        if (!string.IsNullOrEmpty(keystoreBase64))
{
    // Удаляем пробелы, переносы строк и BOM
    string cleanedBase64 = keystoreBase64.Trim()
                                         .Replace("\r", "")
                                         .Replace("\n", "")
                                         .Trim('\uFEFF');

    // Создаем временный файл keystore
    tempKeystorePath = Path.Combine(Path.GetTempPath(), "TempKeystore.jks");
    File.WriteAllBytes(tempKeystorePath, Convert.FromBase64String(cleanedBase64));

    PlayerSettings.Android.useCustomKeystore = true;
    PlayerSettings.Android.keystoreName = tempKeystorePath;
    PlayerSettings.Android.keystorePass = keystorePass;
    PlayerSettings.Android.keyaliasName = keyAlias;
    PlayerSettings.Android.keyaliasPass = keyPass;

    Debug.Log("Android signing configured from Base64 keystore.");
}
        else
        {
            Debug.LogWarning("Keystore Base64 not set. APK/AAB will be unsigned.");
        }

        // ========================
        // Общие параметры сборки
        // ========================
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        // ========================
        // 1. Сборка AAB
        // ========================
        EditorUserBuildSettings.buildAppBundle = true;
        options.locationPathName = aabPath;

        Debug.Log("=== Starting AAB build to " + aabPath + " ===");
        BuildReport reportAab = BuildPipeline.BuildPlayer(options);
        if (reportAab.summary.result == BuildResult.Succeeded)
            Debug.Log("AAB build succeeded! File: " + aabPath);
        else
            Debug.LogError("AAB build failed!");

        // ========================
        // 2. Сборка APK
        // ========================
        EditorUserBuildSettings.buildAppBundle = false;
        options.locationPathName = apkPath;

        Debug.Log("=== Starting APK build to " + apkPath + " ===");
        BuildReport reportApk = BuildPipeline.BuildPlayer(options);
        if (reportApk.summary.result == BuildResult.Succeeded)
            Debug.Log("APK build succeeded! File: " + apkPath);
        else
            Debug.LogError("APK build failed!");

        Debug.Log("=== Build script finished ===");

        // ========================
        // Удаление временного keystore
        // ========================
        if (!string.IsNullOrEmpty(tempKeystorePath) && File.Exists(tempKeystorePath))
        {
            File.Delete(tempKeystorePath);
            Debug.Log("Temporary keystore deleted.");
        }
    }
}
