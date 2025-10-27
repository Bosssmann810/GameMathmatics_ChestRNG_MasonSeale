using JetBrains.Annotations;
using System;
using UnityEngine;
using TMPro;
using UnityEngine.Rendering;

public class controller : MonoBehaviour
{
    public int Wochest;
    public int Brchest;
    public int Slchest;
    public int Gochest;
    public int Plchest;
    public TextMeshProUGUI text;
    public TextMeshProUGUI ttext;
    public string currentchest;
    public int Wc;
    public int Wu;
    public int Wr;
    public int We;
    public int Wl;
    public int Bc;
    public int Bu;
    public int Br;
    public int Be;
    public int Bl;
    public int Sc;
    public int Su;
    public int Sr;
    public int Se;
    public int Sl; 
    public int Gc;
    public int Gu;
    public int Gr;
    public int Ge;
    public int Gl;
    public int Pc;
    public int Pu;
    public int Pr;
    public int Pe;
    public int Pl;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        text.text = "Press space";
    }

    private void spawnchest()
    { 
        int totalweight = Wochest + Brchest + Slchest + Gochest + Plchest;
        int letsgogambling = UnityEngine.Random.Range(0, totalweight);
        if(letsgogambling < Wochest)
        {
            text.text = "you got a wood chest";
            Debug.Log("odd were " + Wochest + "/" + totalweight + "for a Wood chest");
            currentchest = "w";
        }
        else if(letsgogambling < (Wochest + Brchest))
        {
            text.text = "you got a bronze chest";
            Debug.Log("odd were " + Brchest + "/" + totalweight + "for a Bronze chest");
            currentchest = "b";
        }
        else if(letsgogambling < (Wochest + Brchest + Slchest))
        {
            text.text = "you got a silver chest";
            Debug.Log("odd were " + Slchest + "/" + totalweight + "for a Silver chest");
            currentchest = "s";
        }
        else if (letsgogambling < (Wochest + Brchest + Slchest + Gochest))
        {
            text.text = "you got a gold chest";
            Debug.Log("odd were " + Gochest + "/" + totalweight + "for a Gold chest");
            currentchest = "g";
        }
        else if (letsgogambling < (Wochest + Brchest + Slchest + Gochest + Plchest))
        {
            text.text = "you got a platinum chest";
            Debug.Log("odd were " + Plchest + "/" + totalweight + "for a Platinum chest");
            currentchest = "p";
        }
        else
        {
            text.text = "I messed up";
            Debug.Log("I messed up");
        }
    }

    private void item()
    {
        if(currentchest == "w")
        {
            int totalweight = Wc + Wu + Wr + We + Wl;
            int letsgogambling = UnityEngine.Random.Range(0, totalweight);
            if (letsgogambling < Wc)
            {
                ttext.text = "and from it you got a common item";
                Debug.Log("odd were " + Wc + "/" + totalweight + "for a common item from a wood chest");
            }
            else if (letsgogambling < (Wc + Wu))
            {
                ttext.text = "and from it you got an uncommon item";
                Debug.Log("odd were " + Wu + "/" + totalweight + "for an uncommon item from a wood chest");
            }
            else if (letsgogambling < (Wc + Wu + Wr))
            {
                ttext.text = "and from it you got a rare item";
                Debug.Log("odd were " + Wr + "/" + totalweight + "for a rare item from a wood chest");

            }
            else if (letsgogambling < (Wc + Wu + Wr + We))
            {
                ttext.text = "and from it you got a epic item";
                Debug.Log("odd were " + We + "/" + totalweight + "for an epic item from a wood chest");

            }
            else if (letsgogambling < (Wc + Wu + Wr + We + Wl))
            {
                ttext.text = "and from it you got a legendary item";
                Debug.Log("odd were " + Wl + "/" + totalweight + "for a legendary from a wood chest");

            }
            else
            {
                ttext.text = "I messed up";
                Debug.Log("I messed up");
            }

        }
        if(currentchest == "b")
        {
            int totalweight = Bc + Bu + Br + Be + Bl;
            int letsgogambling = UnityEngine.Random.Range(0, totalweight);
            if (letsgogambling < Bc)
            {
                ttext.text = "and from it you got a common item";
                Debug.Log("odd were " + Bc + "/" + totalweight + "for a common item from a bronze chest");
            }
            else if (letsgogambling < (Bc + Bu))
            {
                ttext.text = "and from it you got an uncommon item";
                Debug.Log("odd were " + Bu + "/" + totalweight + "for an uncommon item from a bronze chest");
            }
            else if (letsgogambling < (Bc + Bu + Br))
            {
                ttext.text = "and from it you got a rare item";
                Debug.Log("odd were " + Br + "/" + totalweight + "for a rare item from a bronze chest");

            }
            else if (letsgogambling < (Bc + Bu + Br + Be))
            {
                ttext.text = "and from it you got a epic item";
                Debug.Log("odd were " + We + "/" + totalweight + "for an epic item from a bronze chest");

            }
            else if (letsgogambling < (Bc + Bu + Br + Be + Bl))
            {
                ttext.text = "and from it you got a legendary item";
                Debug.Log("odd were " + Bl + "/" + totalweight + "for a legendary from a bronze chest");

            }
            else
            {
                ttext.text = "I messed up";
                Debug.Log("I messed up");
            }
        }
        if(currentchest == "s")
        {
            int totalweight = Sc + Su + Sr + Se + Sl;
            int letsgogambling = UnityEngine.Random.Range(0, totalweight);
            if (letsgogambling < Sc)
            {
                ttext.text = "and from it you got a common item";
                Debug.Log("odd were " + Sc + "/" + totalweight + "for a common item from a silver chest");
            }
            else if (letsgogambling < (Sc + Su))
            {
                ttext.text = "and from it you got an uncommon item";
                Debug.Log("odd were " + Su + "/" + totalweight + "for an uncommon item from a silver chest");
            }
            else if (letsgogambling < (Sc + Su + Sr))
            {
                ttext.text = "and from it you got a rare item";
                Debug.Log("odd were " + Sr + "/" + totalweight + "for a rare item from a silver chest");

            }
            else if (letsgogambling < (Sc + Su + Sr + Se))
            {
                ttext.text = "and from it you got a epic item";
                Debug.Log("odd were " + Se + "/" + totalweight + "for an epic item from a silver chest");

            }
            else if (letsgogambling < (Sc + Su + Sr + Se + Sl))
            {
                ttext.text = "and from it you got a legendary item";
                Debug.Log("odd were " + Sl + "/" + totalweight + "for a legendary from a silver chest");

            }
            else
            {
                ttext.text = "I messed up";
                Debug.Log("I messed up");
            }
        }
        if (currentchest == "g")
        {
            int totalweight = Gc + Gu + Gr + Ge + Gl;
            int letsgogambling = UnityEngine.Random.Range(0, totalweight);
            if (letsgogambling < Gc)
            {
                ttext.text = "and from it you got a common item";
                Debug.Log("odd were " + Gc + "/" + totalweight + "for a common item from a gold chest");
            }
            else if (letsgogambling < (Gc + Gu))
            {
                ttext.text = "and from it you got an uncommon item";
                Debug.Log("odd were " + Wu + "/" + totalweight + "for an uncommon item from a gold chest");
            }
            else if (letsgogambling < (Gc + Gu + Gr))
            {
                ttext.text = "and from it you got a rare item";
                Debug.Log("odd were " + Gr + "/" + totalweight + "for a rare item from a gold chest");

            }
            else if (letsgogambling < (Gc + Gu + Gr + Ge))
            {
                ttext.text = "and from it you got a epic item";
                Debug.Log("odd were " + Ge + "/" + totalweight + "for an epic item from a gold chest");

            }
            else if (letsgogambling < (Gc + Gu + Gr + Ge + Gl))
            {
                ttext.text = "and from it you got a legendary item";
                Debug.Log("odd were " + Gl + "/" + totalweight + "for a legendary from a gold chest");

            }
            else
            {
                ttext.text = "I messed up";
                Debug.Log("I messed up");
            }
        }
        if (currentchest == "p")
        {
            int totalweight = Pc + Pu + Pr + Pe + Pl;
            int letsgogambling = UnityEngine.Random.Range(0, totalweight);
            if (letsgogambling < Pc)
            {
                ttext.text = "and from it you got a common item";
                Debug.Log("odd were " + Pc + "/" + totalweight + "for a common item from a platinum chest");
            }
            else if (letsgogambling < (Pc + Pu))
            {
                ttext.text = "and from it you got an uncommon item";
                Debug.Log("odd were " + Pu + "/" + totalweight + "for an uncommon item from a platinum chest");
            }
            else if (letsgogambling < (Pc + Pu + Pr))
            {
                ttext.text = "and from it you got a rare item";
                Debug.Log("odd were " + Pr + "/" + totalweight + "for a rare item from a platinum chest");

            }
            else if (letsgogambling < (Pc + Pu + Pr + Pe))
            {
                ttext.text = "and from it you got a epic item";
                Debug.Log("odd were " + Pe + "/" + totalweight + "for an epic item from a platinum chest");

            }
            else if (letsgogambling < (Pc + Pu + Pr + Pe + Pl))
            {
                ttext.text = "and from it you got a legendary item";
                Debug.Log("odd were " + Pl + "/" + totalweight + "for a legendary from a platinum chest");

            }
            else
            {
                ttext.text = "I messed up";
                Debug.Log("I messed up");
            }
        }


    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            spawnchest();
            item();
        }
        
    }
}
