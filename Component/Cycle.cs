using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Qcd.TRNSYS.Studio.PlugIn.Component
{
    /// <summary>
    /// Cycle class
    /// </summary>
    public class Cycle : ObservableObject
    {
        private int cycleRepetition;
        /// <summary>
        /// CycleRepetition
        /// </summary>
        public int CycleRepetition
        {
            get { return this.cycleRepetition; }
            set { this.SetProperty(ref this.cycleRepetition, value); }
        }

        private int firstVar;
        /// <summary>
        /// FirstVar
        /// </summary>
        public int FirstVar
        {
            get { return this.firstVar; }
            set { this.SetProperty(ref this.firstVar, value); }
        }

        private int lastVar;
        /// <summary>
        /// LastVar
        /// </summary>
        public int LastVar
        {
            get { return this.lastVar; }
            set { this.SetProperty(ref this.lastVar, value); }
        }
    }
}