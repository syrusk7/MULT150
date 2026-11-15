using UnityEngine;
public class PrefabGenerator : MonoBehaviour
{
    public GameObject prefab;
    void Update()
    {
        // Whenever we hit the B key we will generate a prefab at the
        // position of the original prefab
        // Whenever we hit the space key, we will generate a prefab at the
        // position of the spawn object that this script is  attached to

        if (Input.GetKeyDown(KeyCode.B))
        {
            Instantiate(prefab);
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(prefab, transform.position, transform.rotation);
        }
    }

    void Start()
    {
        for(int i=0; i<=10; i++)
        {
            Vector3 position = new Vector3(0f+(i*3), -2f, -5f);
            Instantiate(prefab, position, transform.rotation);
        }
    }
}
