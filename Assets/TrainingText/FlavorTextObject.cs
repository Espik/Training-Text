using System.Linq;

public class FlavorTextObject {
    private string moduleName;
    private string moduleID;
    private int year;
    private int month;
    private int day;
    private string flavorText;

    private bool hasQuotes = false;
    private bool startsDP = false;

    private readonly char[] validLetters = { 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P' };

    public FlavorTextObject() {
        moduleName = "Wires";
        moduleID = "Wires";
        year = 2015;
        month = 10;
        day = 8;
        flavorText = "Cut all the things. No, wait, cut only what is needed.";
    }

    public FlavorTextObject(string moduleName, string moduleID, int year, int month, int day, string flavorText) {
        this.moduleName = moduleName;
        this.moduleID = moduleID;
        this.year = year;
        this.month = month;
        this.day = day;
        this.flavorText = flavorText;

        if (flavorText.Contains("\""))
            hasQuotes = true;

        startsDP = CheckStartsDP(this.moduleName);
    }


    public string GetModuleName() {
        return moduleName;
    }

    public string GetModuleID() {
        return moduleID;
    }

    public int GetYear() {
        return year;
    }

    public int GetMonth() {
        return month;
    }

    public int GetDay() {
        return day;
    }

    public string GetFlavorText() {
        return flavorText;
    }

    public bool GetHasQuotes() {
        return hasQuotes;
    }

    public bool GetStartsDP() {
        return startsDP;
    }


    // Determines if the module name starts with D-P
    private bool CheckStartsDP(string txt) {
        // Removes the word "needy"
        if (txt.Length > 6 && txt.Substring(0, 6) == "Needy ")
            txt = txt.Substring(6, txt.Length - 6);

        foreach (char letter in validLetters)
            if (txt.First() == letter)
                return true;

        return false;
    }
}