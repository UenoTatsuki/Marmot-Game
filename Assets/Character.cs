using UnityEngine;

public class Character : MonoBehaviour
{
    public string characterName = "マーモット";
    public int maxHP = 100;
    public int currentHP = 100;
    public int attackPower = 20;

    public int level = 1;
    public int currentExp = 0;
    public int expToNextLevel = 100;

    public int grassCount = 3;   // おいしい牧草の所持数

    public void GainExp(int amount)
    {
        currentExp += amount;
        Debug.Log(characterName + " は " + amount + " の経験値を得た！");

        while (currentExp >= expToNextLevel)
        {
            currentExp -= expToNextLevel;
            LevelUp();
        }
    }

    public void LevelUp()
    {
        level++;
        maxHP += 20;
        attackPower += 5;
        currentHP = maxHP;
        expToNextLevel += 50;

        Debug.Log(characterName + " はレベル " + level + " に上がった！（最大げんき:" + maxHP + " こうげき:" + attackPower + "）");
    }

    public void Heal(int amount)
    {
        currentHP += amount;
        if (currentHP > maxHP)
        {
            currentHP = maxHP;
        }
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        if (currentHP < 0)
        {
            currentHP = 0;
        }
    }
}