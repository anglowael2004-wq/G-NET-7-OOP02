using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dimo
{
    internal class todolist
    {
        #region indexer
        private string[] _tasks = new string[10];
        public string this[int index]
        {
            get { return _tasks[index]; }
            set { _tasks[index] = value; }
        }
        public bool AddTask(string task)
        {
            for (int i = 0; i < _tasks.Length; i++)
            {
                if (_tasks[i] == null)
                {
                    _tasks[i] = task;
                    return true; // Task added successfully
                }
            }
            return false; // No space to add the task
            #endregion

        }
    }
}
