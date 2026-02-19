using System;
using System.Collections;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class HouseDropper : MonoBehaviour
{
    [SerializeField] GameObject hook;
    [SerializeField] GameObject newHook;
    [SerializeField] GameObject spawnHere;
    [SerializeField] GameObject block;
    [SerializeField] GameObject cam;
    [SerializeField] GameObject startEndRoot;
    [SerializeField] float hookSpeed = 5;
    [SerializeField] Transform start;
    [SerializeField] Transform end;
    [SerializeField] Vector3 targetPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        targetPos = end.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            SpawnBlock();
            MoveCam();
        }
        HookMovement();

        //Debug.Log("Target pos: " + targetPos);
        //Debug.Log("Start pos: " + start.position);
        //Debug.Log("End pos: " + end.position);
        Debug.Log("Hook pos: "+hook.transform.position);
    }

    private void HookMovement()
    {
        if (Vector2.Distance(hook.transform.position, end.position) < 0.05f)
        {
            targetPos = start.position;
            Debug.Log("start test");
        }

        if (Vector2.Distance(hook.transform.position, start.position) < 0.05f)
        {
            targetPos = end.position;
            Debug.Log("end test");

        }

        hook.transform.position = Vector3.MoveTowards(hook.transform.position, targetPos, hookSpeed * Time.deltaTime);
    }


    private void SpawnBlock()
    {
            Instantiate(block, spawnHere.transform.position, spawnHere.transform.rotation);
    }

    private void MoveCam()
    {

        cam.transform.position += new Vector3(0, 1, 0);
        //startEndRoot.transform.position += new Vector3(0, 1, 0);
        start.transform.position += new Vector3(0, 1, 0);
        end.transform.position += new Vector3(0, 1, 0);
        targetPos += new Vector3(0, 1, 0);
    }
}