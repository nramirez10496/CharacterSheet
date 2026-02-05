using UnityEngine;

public class CharacterSheet : MonoBehaviour
{
    //variables
    [SerializeField] string charName; //character name
    [SerializeField] int profBonus; //proficiency bonus
    [SerializeField] bool finWeapon; //using a finesse weapon
    [SerializeField, Range(-5, 5)] int strMod; //strength modifier from -5 to 5 
    [SerializeField , Range(-5, 5)] int dexMod; //dexterity modifier from -5 to 5 


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int strORdex; // str or dex that will be used for calculations
        //figure out if str or dex will be used in modifier clalculations 
        if (finWeapon)//if there IS a finesse weapon
        {
            strORdex = Mathf.Max(strMod, dexMod); //use MAX of (STR or DEX)
        }
        else //no finWeapon 
        {
            strORdex = strMod;//use STR
        }

        //calculate hitModifier (either str or dex + prof bonus) and add + sign on positives
        int hitModifier = strORdex + profBonus;
        string hitModifierWSign;//save as string with signs
        if (hitModifier >= 0)//+ for positive numbers
        {
            hitModifierWSign = "+" + hitModifier;
        }
        else//negative
        {
            hitModifierWSign = hitModifier.ToString();//convert to string
        }



        //print character name and hit modifier
        Debug.Log(charName + "'s hit modifier is " + hitModifierWSign);

        //print enemy ac 
        int enemyAC = Random.Range(10, 21);//to save AC for calculations
        Debug.Log("The enemy's AC is " + enemyAC);

        //print what character rolled on D20 and calculate total 
        int d20 = Random.Range(1, 21);//save roll for calculations
        Debug.Log(charName + " rolled a " + d20);
        int rollAndMod = d20 + hitModifier;// D20 roll + hit modifier (either str or dex + prof bonus)

        //hit or miss calculations
        if (rollAndMod >= enemyAC)//character is higher than enemy's AC
        {
            Debug.Log("Enemy is hit!");
        }
        else//character is lower
        {
            Debug.Log(charName + "'s attack missed!");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
