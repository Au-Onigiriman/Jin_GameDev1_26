using UnityEngine;

public class test : MonoBehaviour
{

    public int MyInt = 1;

    public float MyFloat = 5.46f;

    public string MyString = "Hello World";

    public bool MyBool = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MyInt = 1;
        MyFloat = 1.12374f;
        MyString = "Hello Worldddddd";
        MyBool = true;
    }

    // Update is called once per frame
    void Update()
    {
        MyInt = MyInt + 1;
        MyFloat = MyFloat - 10.12374f;
        MyString = MyString + "d";
        MyBool = !MyBool;
    }
}
