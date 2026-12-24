using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

using CommunityToolkit.Mvvm.ComponentModel;

namespace Qcd.TRNSYS.Studio.PlugIn.Component
{
    /// <summary>
    /// Exchange Fileの各パラメータ(Parameters/Inputs/etc...)の抽象クラス
    /// </summary>
    public abstract class AbstractVariableSet : ObservableObject
    {

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public AbstractVariableSet()
        {
            //this.variableItems = new List<Variable>();
        }

    }
}
