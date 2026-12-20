using System;
using System.Xml;
using McTools.Xrm.Connection;

namespace DataImport
{
    public sealed class Settings
    {
        private static volatile Settings instance;
        private static object syncRoot = new Object();

        private Settings() { }

        public static Settings Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (syncRoot)
                    {
                        if (instance == null)
                            instance = new Settings();
                    }
                }

                return instance;
            }
            private set
            {
                instance = value;
            }
        }

        public string Entity { get; set; } // The entity that is being loaded to
        public string CrmAction { get; set; } // The action being run
        public string OptionSetValuesOrLabel { get; set; } // Whether option sets are values or labels
        public string MultiSelectDelimiter { get; set; } // The delimiter separating values in multiselect option set cells
        public string LookupFoundMultipleRecords { get; set; } // What to do if multiple records are found in a lookup
        public string KeyFoundMultipleRecords { get; set; } // What to do if multiple records are found for the updated or deleted record
        public bool CompleteRecordsPostAction { get; set; } // Allows support for completing records as part of record creation
        public SerializableDataTable XMLTableMapping { get; set; } // An XML serializable version of the mapping table between the source and the destination
        public void LoadSettingsFromXML(string filePath)
        {
            // Load settings from file
            try
            {
                XmlDocument xmlDocument = new XmlDocument();
                xmlDocument.Load(filePath);
                Settings tempSettings = (Settings)XmlSerializerHelper.Deserialize(xmlDocument.OuterXml, typeof(Settings));
                
                Instance.Entity = tempSettings.Entity;
                Instance.CrmAction = tempSettings.CrmAction;
                Instance.OptionSetValuesOrLabel = tempSettings.OptionSetValuesOrLabel;
                Instance.MultiSelectDelimiter = tempSettings.MultiSelectDelimiter;
                Instance.LookupFoundMultipleRecords = tempSettings.LookupFoundMultipleRecords;
                Instance.KeyFoundMultipleRecords = tempSettings.KeyFoundMultipleRecords;
                Instance.CompleteRecordsPostAction = tempSettings.CompleteRecordsPostAction;
                Instance.XMLTableMapping = tempSettings.XMLTableMapping;
            }
            catch (Exception innerException)
            {
                throw new Exception("Error attempting to process setting file \"" + filePath + "\"", innerException);
            }
        }
        
        public void SaveSettingsToXML(string filePath)
        {
            try
            {
                // Save settings to an XML file
                XmlSerializerHelper.SerializeToFile(Instance, filePath);
            }
            catch (Exception innerException)
            {
                throw new Exception("Error attempting to save file to \"" + filePath + "\"", innerException);
            }
        }

        public void Reset()
        {
            Entity = null;
            CrmAction = null;
            OptionSetValuesOrLabel = null;
            MultiSelectDelimiter = null;
            LookupFoundMultipleRecords = null;
            KeyFoundMultipleRecords = null;
            CompleteRecordsPostAction = false;
        }

    }
 

}