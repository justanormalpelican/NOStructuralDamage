using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.Networking;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace NOStructuralDamage.Audio;

/*
Handles the loading of custom sounds.
*/

public record SoundFileRecord(string Name, AudioType Type);

public static class CustomSounds
{
    private static readonly Regex s_removeFileExtension                 = new(@".*(?=\.)");
    private static readonly Dictionary<string, AudioClip> s_audioFiles  = [];

    public static async Task Initialise(SoundFileRecord[] fileRegistry)
    {
        s_audioFiles.Clear();

        List<Task<AudioClip>> allTasks = [];
        foreach (SoundFileRecord file in fileRegistry)
        {
            allTasks.Add(Load(file));
        }

        AudioClip[] audioClips = await Task.WhenAll(allTasks);

        foreach (AudioClip audioClip in audioClips)
        {
            Plugin.Log.LogDebug($"Loaded audio file \"{audioClip.name}\".");
            s_audioFiles.Add(audioClip.name, audioClip);
        }
    }

    public static AudioClip Get(string name)
    {
        if (name is null) return null;
        if (!s_audioFiles.TryGetValue(name, out AudioClip clip))
        {
            Plugin.Log.LogError($"Attempted to fetch AudioClip \"{name}\" but found no loaded files of the exact name.");
            return null;
        }

        return clip;
    }

    private static async Task<AudioClip> Load(SoundFileRecord file)
    {
        if (file is null) return null;

        string path = Path.Combine(Plugin.BaseDirectory, "Assets", file.Name);

         if (!File.Exists(path))
        {
            Plugin.Log.LogError($"Sound file does not exist. ({path})");
            return null;
        }

        using (UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip(path, file.Type))
        {
            var operation = request.SendWebRequest();

            while (!operation.isDone)
            {
                await Task.Yield();
            }

            if (request.result != UnityWebRequest.Result.Success)
            {
                Plugin.Log.LogError($"Failed to load sound file: {request.error}");
                return null;
            }

            AudioClip audioClip = DownloadHandlerAudioClip.GetContent(request);
            audioClip.name = s_removeFileExtension.Match(file.Name).Value;
            return audioClip;
        };
    }
}