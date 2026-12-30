using System;
using System.Collections.Generic;
using System.Text;

namespace _20261230_DelegatesDemo
{
    public class Publisher
    {
        private NewIteration _newIteration;

        private int _iterationCount;

        public Publisher(int iterationCount)
        {
            _iterationCount = iterationCount;
        }

        //public void Subscribe(NewIteration newIterationHandler)
        //{
        //    _newIteration += newIterationHandler;
        //}

        //public void UnSubscribe(NewIteration newIterationHandler)
        //{
        //    _newIteration -= newIterationHandler;
        //}

        public event NewIteration NewIterationEvent
        {
            add    // Subscribe()
            {
                _newIteration += value;
            }
            remove    // UnSubscribe()
            {
                _newIteration -= value;
            }
        }

        public void Run()
        {
            Console.WriteLine("---<   Publisher is running:   >--- --- ---");
            for (int i = 0; i < _iterationCount; i++)
            {
                if (_newIteration != null)
                {
                    _newIteration(i);
                }                

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Publisher iteration {0}", i);
            }
        }
    }
}
