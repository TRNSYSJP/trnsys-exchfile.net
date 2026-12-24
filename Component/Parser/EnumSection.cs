using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Qcd.TRNSYS.Studio.PlugIn.Component
{
    /// <summary>
    /// Enumeration for setcions
    /// </summary>
    internal enum EnumSection
    {
        Header,
        INPUTS,
        PARAMETERS,
        DERIVATIVES,
        EXTERNAL_FILES,
        SPECIAL_CARDS,
        COMMENTS,
        OUTPUTS
    }
}