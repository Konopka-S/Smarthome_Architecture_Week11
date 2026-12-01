using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHomeController
{
    public class DeviceStorage
    {
        private string filePath;

        public string FilePath
        {
            get { return filePath; }
            set { filePath = value; }
        }

        // constructor
        public DeviceStorage(string csv_filePath)
        {
            this.FilePath = csv_filePath;
        }

        public bool fileExists()
        {
            return File.Exists(filePath);
        }

    }
}
