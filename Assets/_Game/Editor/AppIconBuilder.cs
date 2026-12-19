#if UNITY_EDITOR
using UnityEditor;
#if UNITY_ANDROID
using UnityEditor.Android;
#endif
using UnityEngine;
[InitializeOnLoad]
// Mitzi face on turquoise: full-bleed art for the default and legacy icons,
// padded art (face inside the central safe zone) for round and adaptive icons.
public static class AppIconBuilder
{
    static AppIconBuilder()=>EditorApplication.delayCall+=Apply;
    [MenuItem("Mitzi/Apply Mitzi Face App Icon")]
    public static void Apply()
    {
        var full=Load("Assets/_Game/Art/AppIcon/mitzi_face_icon.png");
        var padded=Load("Assets/_Game/Art/AppIcon/mitzi_face_adaptive.png");
        if(full==null||padded==null)return;
        PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown,new[]{full});
#if UNITY_ANDROID
        foreach(var kind in new[]{AndroidPlatformIconKind.Legacy,AndroidPlatformIconKind.Round,AndroidPlatformIconKind.Adaptive})
        {
            var icons=PlayerSettings.GetPlatformIcons(BuildTargetGroup.Android,kind);
            var texture=kind==AndroidPlatformIconKind.Legacy?full:padded;
            foreach(var icon in icons)
            {
                for(int layer=0;layer<icon.maxLayerCount;layer++)icon.SetTexture(texture,layer);
            }
            PlayerSettings.SetPlatformIcons(BuildTargetGroup.Android,kind,icons);
        }
#endif
    }
    static Texture2D Load(string path)
    {
        var importer=AssetImporter.GetAtPath(path) as TextureImporter;if(importer==null)return null;
        if(importer.textureType!=TextureImporterType.Default || importer.maxTextureSize<2048 || importer.mipmapEnabled)
        { importer.textureType=TextureImporterType.Default;importer.maxTextureSize=2048;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport(); }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
}
#endif
