using UnityEngine;
using DG.Tweening;

public class ScreenMove : MonoBehaviour
{
    [SerializeField] private float _distToMove = 10f;
    [SerializeField] private float _duration = 1f;
    void Start()
    {
        StartSceneEventManage.Instance.e_GameStarted += MoveScreen;
    }

    private void MoveScreen()
    {
        Debug.Log("Ran");
        transform.DOMove(new Vector3(transform.position.x, transform.position.y + _distToMove, transform.position.z), _duration);
    }
}
