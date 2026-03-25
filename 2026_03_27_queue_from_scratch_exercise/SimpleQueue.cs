using System;
using System.Collections.Generic;
using System.Text;

namespace App.Classes
{
    internal class SimpleQueue
    {
        private string[] Items = new string[10];
        private int Count = 0;

        public void Enqueue(string item)
        {
            Items[Count] = item;
            Count++;
        }

        public string Dequeue()
        {
            string item = Items[0];
            
            for (int i = 0; i < Items.Length; i++)
            {
                if (i == Items.Length - 1)
                {
                    Items[i] = null;
                    break;
                }

                Items[i] = Items[i + 1];
            }

            Count--;
            return item;
        }
    }
}
