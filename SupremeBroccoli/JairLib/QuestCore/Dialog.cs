using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JairLib.QuestCore
{
    public class DialogPrompt
    {
        public DialogPrompt()
        {
        }
        public string Text { get; set; }
        public DialogResponse[]? Responses { get; set; }
        public int DialogIndex { get; set; }
        public string? QuestItem { get; set; }
        public string ResponsesAsString(string _someStupidString)
        {
            foreach (var response in Responses)
            {
                _someStupidString += response.Text + "\n";
            }
            return _someStupidString;
        }
    }
    public class DialogResponse()
    {
        public string Text { get; set; }
        public int NextDialogIndex { get; set; }
    }
}
