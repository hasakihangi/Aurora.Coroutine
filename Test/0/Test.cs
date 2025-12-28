using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour
{
    
    private CoroutineHandle handle;
    
    void Start()
    {
        handle = CoroutineManager.Instance.RunCoroutine(TestWhenAll());
        // handle = CoroutineManager.Instance.RunCoroutine(new CoroutineQueueEnumerable(Task1(), Task2(), Task3()));
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            handle.SetCancel();
        }
    }
    
    private IEnumerable TestEnumerable()
    {
        float elapsed = 0f;
        Debug.Log("start!");
        while (elapsed <= 2f)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }
        Debug.Log("end!");
    }

    private IEnumerable TestNestedCoroutine()
    {
        Debug.Log("outer start!");
        
        foreach (var _ in TestEnumerable())
        {
            yield return null;
        }
        
        // IEnumerator enumerator = TestEnumerable().GetEnumerator();
        // try
        // {
        //     while (enumerator.MoveNext())
        //     {
        //         var _ = enumerator.Current;  
        //         yield return null;
        //     }
        // }
        // finally
        // {
        //     (enumerator as IDisposable)?.Dispose();
        // }
        Debug.Log("outer end!");
    }

    private IEnumerable Task1()
    {
        foreach (var _ in new DelayEnumerable(1f)) { yield return null; }
        Debug.Log("task 1 end!");
    }

    private IEnumerable Task2()
    {
        foreach (var _ in new DelayEnumerable(2f)) { yield return null; }
        Debug.Log("task 2 end!");
    }

    private IEnumerable Task3()
    {
        foreach (var _ in new DelayEnumerable(3f)) { yield return null; }
        Debug.Log("task 3 end!");
    }
    
    private IEnumerable TestWhenAll()
    {
        Debug.Log("start!");

        foreach (var _ in new WhenAllEnumerable(Task1(), Task2(), Task3()))
        {
            yield return null;
        }
        
        Debug.Log("end!");
    }
}
