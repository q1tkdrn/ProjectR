using UnityEngine;
using System.Collections.Generic;
using System;
using MiniJSON;
using System.IO;


public class DataManager
{

    public string jsonData;
    Dictionary<string, object> jsonDictionary;

    public bool loadFile(String filePath)
    {
        if (File.Exists(Application.persistentDataPath + "/" + filePath))
        {
            jsonData = File.ReadAllText(Application.persistentDataPath + "/" + filePath);
            jsonDictionary = Json.Deserialize(jsonData) as Dictionary<string, object>;
            return true;

        } else return false;
    }
    public void saveFile(string filePath)
    {
        string json = Json.Serialize(jsonDictionary);
        File.WriteAllText(Application.persistentDataPath + "/" + filePath, json);
    }
    public void createFile(string filePath, string json)
    {
        File.WriteAllText(Application.persistentDataPath + "/" + filePath, json);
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