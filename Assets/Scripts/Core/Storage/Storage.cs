using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class Storage
{
    private readonly Dictionary<string, object> _data = new();

    public Storage()
    {
        string path = GetPath("", type: EFileType.Directory);
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }
    }

    public void Dump()
    {
        foreach (var data in _data)
        {
            if (!Directory.Exists(Path.GetDirectoryName(data.Key)))
                Directory.CreateDirectory(Path.GetDirectoryName(data.Key));

            string json = JsonConvert.SerializeObject(data.Value);

            File.WriteAllText(data.Key, json);
        }
    }

    public void Save(string fileName, object data, EPathOption option = EPathOption.LocalSave)
    {
        //Debug.Log($"Save: {fileName}");
        string path = GetPath(fileName, option: option);

        if (option == EPathOption.LocalSave)
        {
            if (_data.ContainsKey(path))
                _data[path] = data;
            else
                _data.Add(path, data);
        }
        else
        {
            if (!Directory.Exists(Path.GetDirectoryName(path)))
                Directory.CreateDirectory(Path.GetDirectoryName(path));

            string json = JsonConvert.SerializeObject(data);
            //Debug.Log(json);
            File.WriteAllText(path, json);
        }
    }

    public void Append(string fileName, object data, EPathOption option = EPathOption.LocalSave)
    {
        string path = GetPath(fileName, option: option);

        if (!Directory.Exists(Path.GetDirectoryName(path)))
            Directory.CreateDirectory(Path.GetDirectoryName(path));

        string json = JsonConvert.SerializeObject(data);
        File.AppendAllText(path, json);
    }

    public void Append(string fileName, IEnumerable<object> data, EPathOption option = EPathOption.LocalSave)
    {
        string path = GetPath(fileName, option: option);

        if (!Directory.Exists(Path.GetDirectoryName(path)))
            Directory.CreateDirectory(Path.GetDirectoryName(path));

        List<string> json = new();
        foreach(object item in data)
            json.Add(JsonConvert.SerializeObject(item));
        File.AppendAllLines(path, json);
    }

    public T Load<T>(string fileName, T defaultValue = default, EPathOption option = EPathOption.LocalSave)
    {
        //Debug.Log($"Load: {fileName}");
        string path = GetPath(fileName, option: option);

        if (_data.ContainsKey(path) && _data[path] is T data)
            return data;

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            //Debug.Log(json);
            T jsonData = JsonConvert.DeserializeObject<T>(json);

            if (_data.ContainsKey(path))
                _data[path] = jsonData;
            else
                _data.Add(path, jsonData);

            return jsonData;
        }

        return defaultValue;
    }

    public void Delete(string fileName, EFileType type, EPathOption option = EPathOption.LocalSave)
    {
        string path = GetPath(fileName, type, option);
        if (Directory.Exists(path))
            Directory.Delete(path, true);
    }

    public IEnumerable<string> GetDirectories(string fileName, EPathOption option = EPathOption.LocalSave)
    {
        string path = GetPath(fileName, EFileType.Directory, option);

        return Directory.GetDirectories(path).Select(directory => new DirectoryInfo(directory).Name);
    }

    private string GetPath(string fileName, EFileType type = EFileType.Json, EPathOption option = EPathOption.LocalSave)
    {
        return Path.Combine(
            option switch
            {
                EPathOption.LocalSave => Application.persistentDataPath,
                EPathOption.Full => "",
                _ => "",
            },
            type switch
            {
                EFileType.Json => $"{fileName}.json",
                EFileType.Directory => fileName,
                _ => fileName
            });
    }
}
