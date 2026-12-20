using UnityEngine;

public class worldState : MonoBehaviour
{
    private int world = 10;

    public void IncreaseWorld()
    {
        if (world < 20)
            world++;
    }

    public void DecreaseWorld()
    {
        if (world > 0)
            world--;
    }

    void Start()
    {
        if (world == 9)
        {

        }

        else if (world == 10 || world == 11)
        {

        }

        else if (world == 12 || world == 13)
        {

        }

        else if (world == 14 || world == 15)
        {

        }

        else if (world == 16 || world == 17) { 
           
        }
    }


}