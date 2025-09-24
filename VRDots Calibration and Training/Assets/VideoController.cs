using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Video;

public class VideoController : MonoBehaviour
{
    public VideoClip[] numberVideos; // Videos 1, 2, 3
    public VideoClip[] letterVideos; // Videos a, b, c, d
    public VideoClip[] calibVideos; // Videos x, y, z
    private VideoPlayer videoPlayer;
    public static string folderPath;
    public static string filePath;

    void Start()
    {
        videoPlayer = gameObject.AddComponent<VideoPlayer>();
        videoPlayer.playOnAwake = false;

        // Set VideoPlayer render mode to Camera Near Plane and disable video scaling
        videoPlayer.renderMode = VideoRenderMode.CameraNearPlane;
        videoPlayer.targetCamera = Camera.main;
        videoPlayer.aspectRatio = VideoAspectRatio.NoScaling;
        //hi
        StartCoroutine(PlayOrderedSequence());
    }

    IEnumerator PlayOrderedSequence()
    {

        System.IO.Directory.CreateDirectory(@"C:\Users\..\Documents\VRDots_Results_New_Trials");
        // Specify the base directory path
        string baseDirectory = @"C:\Users\cavelab\Documents\VRDots_Results_New_Trials";

        // Create a folder with the current date and time inside the base directory
        string folderName = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        folderPath = Path.Combine(baseDirectory, folderName);
        Directory.CreateDirectory(folderPath);

        // Create a text file to store the order of shuffled number videos inside the created folder
        filePath = Path.Combine(folderPath, "NumberVideoOrder.txt");
        StreamWriter writer = new StreamWriter(filePath);

        // Write the order of shuffled number videos to the text file
        ShuffleVideos(numberVideos);
        for (int i = 0; i < numberVideos.Length; i++)
        {
            writer.WriteLine(numberVideos[i].name);
        }

        // Close the text file
        writer.Close();

        for (int x = 0; x < 5; x++)
        {
            PlayVideo(calibVideos[x]);
            yield return new WaitForSeconds((float)videoPlayer.clip.length);
        }

        // Play the shuffled number videos between ordered letter videos
        for (int i = 0; i < Mathf.Max(numberVideos.Length, letterVideos.Length); i++)
        {
            PlayVideo(letterVideos[i % letterVideos.Length]);
            yield return new WaitForSeconds((float)videoPlayer.clip.length);

            if (i < numberVideos.Length)
            {
                PlayVideo(numberVideos[i]);
                yield return new WaitForSeconds((float)videoPlayer.clip.length);
            }
        }
    }

    void PlayVideo(VideoClip videoClip)
    {
        videoPlayer.Stop();
        videoPlayer.clip = videoClip;
        videoPlayer.Play();
    }

    // Fisher-Yates shuffle algorithm
    void ShuffleVideos(VideoClip[] videos)
    {
        int n = videos.Length;
        while (n > 1)
        {
            n--;
            int k = UnityEngine.Random.Range(0, n + 1);
            VideoClip value = videos[k];
            videos[k] = videos[n];
            videos[n] = value;
        }
    }
}
