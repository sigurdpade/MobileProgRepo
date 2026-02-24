public class DodgerAttributes
{
    public int curHealth;
    public int maxHealth;
    public int curScore;

    //Class constructor to set initial values.
    public DodgerAttributes(int curHealth, int maxHealth, int curScore)
    {
        this.curHealth = curHealth;
        this.maxHealth = maxHealth;
        this.curScore = curScore;
    }

   //Public getters for our DodgerAttributes. 
    public int GetCurrentHealth()
    {
        return curHealth;
    }

        public int GetMaximumHealth()
    {
        return maxHealth;
    }

        public int GetCurrentScore()
    {
        return curScore;
    }

    //Public setters for our DodgerAttributes.
    public void SetCurrentHealth(int value)
    {
        curHealth = value;
    }

        public void SetMaximumHealth(int value)
    {
        maxHealth = value;
    }

        public void SetCurrentScore(int value)
    {
        curScore = value;
    }
}
