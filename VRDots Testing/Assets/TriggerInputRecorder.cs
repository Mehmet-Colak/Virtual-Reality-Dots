using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Valve.VR;


public class TriggerInputRecorder : MonoBehaviour
{
    //File Variables
    private string fileName = "Triggers.txt";
    private string filePath;
    private List<string> timeStamps;
    private StreamWriter writer;

    //Controller Variables
    public SteamVR_Action_Boolean triggerAction;
    public SteamVR_ActionSet actionSet;

    private void Start()
    {
        //Build Writer
        buildFileWriter();

        //Instantiate list
        timeStamps = new List<string>();

        //Set all input sources to accessible
        actionSet.Activate(SteamVR_Input_Sources.Any, 0, true);
    }


    private void buildFileWriter()
    {
        // Set the path where you want to save the timestamps file
        filePath = Path.Combine(VideoController.folderPath, fileName);

        //Ensure Folder Exists
        if (filePath != null)
        {
            //Build Writer
            writer = new StreamWriter(filePath);
        }
        else //If Path Doesn't exist
        {
            //Log Error
            Debug.LogError(fileName + " Not Found In Scope");
        }
    }
 
    //Check Each Frame
    public void Update()
    {
        //Check if trigger is pressed
        //NOTE: Must be written this way
        bool triggerActioned = triggerAction.GetStateDown(SteamVR_Input_Sources.Any);
        if(triggerActioned)
        {
            //Make new list if empty, else keep
            timeStamps = timeStamps ?? new List<string>();

            //Add string to timestamp list
            timeStamps.Add("Timestamp: " + Time.time.ToString());
        }
    }

    //Write to File
    private void writeToFile()
    {
        //Check if writer is null
        if (writer != null)
        {
            //Iterate through time stamp list
            for (int i = 0; i < timeStamps.Count; i++)
            {
                //Write Time Stamp on New Line
                writer.WriteLine(timeStamps[i]);
            }
        }

        //Debug.Log("WROTE TO FILE");
    }

    private void OnDestroy()
    {
        // Close the StreamWriter when the script is destroyed
        if (writer != null)
        {
            writeToFile();
            writer.Close();
        }
    }
}
