using CommunityToolkit.Mvvm.ComponentModel;

namespace Qcd.TRNSYS.Studio.PlugIn.Equation
{
    public class Variable : ObservableObject
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name">Variable name</param>
        /// <param name="equ">Equation</param>
        /// <param name="comment">Comment of the equation</param>
        /// <param name="status">Connection status</param>
        public Variable(string name, string equ, string comment, EnumConnectionStatus status )
        {
            this.name = name;
            this.equation = equ;
            this.comment = comment;
            this.connectionStatus = status;
        }
        private string name;
        /// <summary>
        /// Variable Name
        /// </summary>
        public string Name
        {
            get { return this.name; }
            set { this.SetProperty(ref this.name, value); }
        }

        private string equation;
        /// <summary>
        /// Equation
        /// </summary>
        public string Equation
        {
            get { return this.equation; }
            set { this.SetProperty(ref this.equation, value); }
        }

        private string comment;
        /// <summary>
        /// Comment
        /// </summary>
        public string Comment
        {
            get { return this.comment; }
            set { this.SetProperty(ref this.comment, value); }
        }

        private EnumConnectionStatus connectionStatus;
        /// <summary>
        /// Connection Status
        /// </summary>
        public EnumConnectionStatus ConnectionStatus
        {
            get { return this.connectionStatus; }
            set { this.SetProperty(ref this.connectionStatus, value); }
        }
    }
}
