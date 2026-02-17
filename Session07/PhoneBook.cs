using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session07
{
    internal class PhoneBook
    {
        // fileds (Attributes)
        string[] _names;
        long[] _numbers;

        int _size;

        // Properties
        public int Size
        {
            get { return _size; }
        }

        public long this[string name]
        {
            get
            {
                if (_names is not null && _numbers is not null)
                {
                    for (int i = 0; i < _names.Length; i++)
                    {
                        if (_names[i] == name)
                        {
                            return _numbers[i];
                        }
                    }
                }

                return -1;
            }

            set
            {
                if (_names is not null && _numbers is not null)
                {
                    for (int i = 0; i < _names.Length; i++)
                    {
                        if (_names[i] == name)
                        {
                            _numbers[i] = value;
                            return; // break
                        }
                    }
                }
            }
        }
        // Constructors
        public PhoneBook(int size)
        {
            _size = size;
            _names = new string[size];
            _numbers = new long[size];

        }

        public string this[int index]
        {
            get
            {
               return $"Position: {index + 1}, Name: {_names[index]}, Number: {_numbers[index]}";
            }
        }
        // Methods (Behaviors)

        public void AddPerson(int position, string name, long number)
        {
            if (_names is not null && _numbers is not null)
            {
                if (position >= 0 && position < _size)
                {
                    _names[position] = name;
                    _numbers[position] = number;
                }
            }
        }
    }
}
