using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class CrossBuilder : MonoBehaviour
{
    public GameObject cubePrefab;
    public int branchLength = 5;
    public float delayBetweenCubes = 0.25f;
    public float delayBeforeExplosion = 5f;
    public float explosionForce = 10f;
    private bool hasStarted = false;
    private List<GameObject> coloredCubes = new List<GameObject>();
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    
    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.sKey.wasPressedThisFrame && !hasStarted)
        {
            hasStarted = true;
            StartCoroutine(BuildCross());
        }
    }
    
    IEnumerator BuildCross()
    {
        int last = branchLength - 1;
        
        for (int y = 0; y < branchLength; y++)
        {
            yield return new WaitForSeconds(delayBetweenCubes);
            CreateCube(y, y);
            
            if (last - y != y)
            {
                yield return new WaitForSeconds(delayBetweenCubes);
                CreateCube(last - y, y);
            }
        }
        
        yield return new WaitForSeconds(delayBeforeExplosion);
        Explode();
    }
    
    void CreateCube(int x, int y)
    {
        GameObject cube = Instantiate(cubePrefab, new Vector3(x, y, 0), Quaternion.identity);
        
        int last = branchLength - 1;
        bool isEnd = (x == 0 || x == last) && (y == 0 || y == last);
        
        if (isEnd)
        {
            cube.GetComponent<Renderer>().material.color = new Color(Random.value, Random.value, Random.value);
            coloredCubes.Add(cube);
        }
    }

    void Explode()
    {
        float middle = (branchLength - 1) / 2f;
        Vector3 center = new Vector3(middle, middle, 0);
        
        float radius = branchLength * 2;
        
        foreach (GameObject cube in coloredCubes)
        {
            Rigidbody body = cube.AddComponent<Rigidbody>();
            body.useGravity = false;
            body.AddExplosionForce(explosionForce, center, radius, 0f, ForceMode.Impulse);
        }
    }
}
