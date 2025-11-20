using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public struct InputAction
{
    public string[] inputTriggers;
    public Action triggerMethod;
    public string description;
    public string name;

    public InputAction(string[] inputTriggers, Action triggerMethod, string description, string name)
    {
        this.inputTriggers = inputTriggers;
        this.triggerMethod = triggerMethod;
        this.description = description;
        this.name = name;
    }
}
