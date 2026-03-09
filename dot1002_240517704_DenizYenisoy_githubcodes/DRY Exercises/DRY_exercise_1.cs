public Text goldText;
public Text crystalText;
public Text foodText;

void UpdateResourceText(Text resourceUI, int amount) 
{
    resourceUI.text = "Amount: " + amount.ToString();
}