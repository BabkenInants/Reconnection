using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Lock : MonoBehaviour
{
    public GameObject unlockedDoor;
    public GameObject LockImage;
    public Text first;
    public Text second;
    public Text third;
    public Text fourth;
    public char[] password = new char[4];
    public char[] symbols;
    private bool check;
    private int index1 = 0;
    private int index2 = 0;
    private int index3 = 0;
    private int index4 = 0;
    private PlayerController pc;
    private PlayerGun pg;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>())
        {
            pc = other.GetComponent<PlayerController>();
            pg = other.GetComponent<PlayerGun>();
            if (pg.killedAllZombies)
            {
                pc.canMove = false;
                pg.canShoot = false;
                LockImage.SetActive(true);
                if (index1 == 0 && index2 == 0 && index3 == 0 && index4 == 0)
                {
                    first.text = symbols[0].ToString();
                    second.text = symbols[0].ToString();
                    third.text = symbols[0].ToString();
                    fourth.text = symbols[0].ToString();
                }

                check = true;
            }
        }
        
    }

    private void Update()
    {
        if (check)
        {
            if (first.text == password[0].ToString() && second.text == password[1].ToString() 
                                                     && third.text == password[2].ToString() && fourth.text == password[3].ToString())
            {
                Unlock();
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                LockImage.SetActive(false);
                check = false;
                pc.canMove = true;
                pg.canShoot = true;
            }
        }   
    }

    void Unlock()
    {
        unlockedDoor.SetActive(true);
        LockImage.SetActive(false);
        check = false;
        gameObject.SetActive(false);
        pc.canMove = true;
        pg.canShoot = true;
    }

    public void next(int id)
    {
        if (id == 0)
        {
            if (index1 == symbols.Length - 1)
                index1 = 0;
            else
                index1++;
            first.text = symbols[index1].ToString();
        }
        else if (id == 1)
        {
            if (index2 == symbols.Length - 1)
                index2 = 0;
            else
                index2++;
            second.text = symbols[index2].ToString();
        }
        else if (id == 2)
        {
            if (index3 == symbols.Length - 1)
                index3 = 0;
            else
                index3++;
            third.text = symbols[index3].ToString();
        }
        else if (id == 3)
        {
            if (index4 == symbols.Length - 1)
                index4 = 0;
            else
                index4++;
            fourth.text = symbols[index4].ToString();
        }
    }

    public void previous(int id)
    {
        if (id == 0)
        {
            if (index1 == 0)
                index1 = symbols.Length - 1;
            else
                index1--;
            first.text = symbols[index1].ToString();
        }
        else if (id == 1)
        {
            if (index2 == 0)
                index2 = symbols.Length - 1;
            else
                index2--;
            second.text = symbols[index2].ToString();
        }
        else if (id == 2)
        {
            if (index3 == 0)
                index3 = symbols.Length - 1;
            else
                index3--;
            third.text = symbols[index3].ToString();
        }
        else if (id == 3)
        {
            if (index4 == 0)
                index4 = symbols.Length - 1;
            else
                index4--;
            fourth.text = symbols[index4].ToString();
        }
    }
}
