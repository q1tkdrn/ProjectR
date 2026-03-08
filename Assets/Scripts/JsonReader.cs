using UnityEngine;
using System.Collections.Generic;
using System;
using MiniJSON;
using System.IO;


public class JsonReader
{

    public string jsonContent;
    Dictionary<string, object> jsonDictionary;

    public void loadFile(String filePath)
    {
        TextAsset jsonFile = Resources.Load<TextAsset>(filePath);
        if (jsonFile == null)
        {
            Debug.LogError("The File is not existed");
            return;
        }
        jsonContent = jsonFile.text;
        jsonDictionary = Json.Deserialize(jsonContent) as Dictionary<string, object>;
    }
    public void saveFile(string filePath)
    {
        string json = Json.Serialize(jsonDictionary);
        File.WriteAllText("Assets/Resources/" + filePath + ".json", json);
    }
    public void UpdateValue<T>(string name, T newValue)
    {
        if (jsonDictionary.ContainsKey(name))
        {
            jsonDictionary[name] = newValue;
        }
        else
        {
            Debug.LogError($"Data with name '{name}' not found.");
        }
    }
    public T getValue<T>(String name)
    {
        if (jsonDictionary.ContainsKey(name))
        {
                object targetData = jsonDictionary[name];
            try
            {
                T convertedItem = (T)Convert.ChangeType(targetData, typeof(T));
                return convertedItem;
            }
            catch (InvalidCastException)
            {
                Debug.LogError($"Failed to cast item '{targetData}' to type '{typeof(T)}' in list '{name}'.");
                return default;
            }
        }
        else
        {
            Debug.LogError($"Data with name '{name}' not found.");
            return default;
        }
    }
    public List<T> getList<T>(string name)
    {
        if (jsonDictionary.ContainsKey(name))
        {
            object targetData = jsonDictionary[name];
            if (targetData is List<object>)
            {
                List<object> objectList = (List<object>)targetData;
                List<T> resultList = new List<T>();

                foreach (object item in objectList)
                {
                    try
                    {
                        T convertedItem = (T)Convert.ChangeType(item, typeof(T));
                        resultList.Add(convertedItem);
                    }
                    catch (InvalidCastException)
                    {
                        Debug.LogError($"Failed to cast item '{item}' to type '{typeof(T)}' in list '{name}'.");
                    }
                }

                return resultList;
            }
            else
            {
                Debug.LogError($"Data with name '{name}' is not a list.");
                return new List<T>();
            }
        }
        else
        {
            Debug.LogError($"Data with name '{name}' not found.");
            return new List<T>();
        }
    }

}