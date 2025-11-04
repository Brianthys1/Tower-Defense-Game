using System.Collections;
using UnityEngine;

public class VisualizerTest : MonoBehaviour
{
    [SerializeField]
    private GameObject visualizerPrefab;
    private GameObject visualizerObject;

    private void Start()
    {
        visualizerObject = Instantiate(visualizerPrefab, transform);
        StartCoroutine(TestVisualizer());

    }

    private IEnumerator TestVisualizer()
    {
        while (true)
        {
            visualizerObject.SetActive(true);
            Debug.Log("Visualizer Activated");
            yield return new WaitForSeconds(1f);
            visualizerObject.SetActive(false);
            Debug.Log("Visualizer Deactivated");
            yield return new WaitForSeconds(1f);
        }
    }
}

