using UnityEngine;

public sealed class Paper_Animation : MonoBehaviour
{
    public GameObject paper;
    [Tooltip("Optional Animator state paths in sequence, from Receive_Paper to Hand_Over_Food.")]
    public string[] paths={"Receive_Paper","Take_Out_Map","Unfold_Map","Read_Map_Idle","Fold_Map","Put_Away_Map","Hand_Over_Food"};
    public int layer;
    Animator animator;
    void Awake(){ animator=GetComponent<Animator>();HidePaper(); }
    public void Play(int step)
    {
        if(!animator || layer>=animator.layerCount || step<0 || step>=paths.Length)return;
        int id=Animator.StringToHash(paths[step]);
        if(animator.HasState(layer,id))animator.CrossFade(id,.08f,layer);
    }
    public void AttachPaper(){ if(paper)paper.SetActive(true); }
    public void UnfoldPaper(){ AttachPaper();Play(2); }
    public void ReadPaper()=>Play(3);
    public void FoldPaper()=>Play(4);
    public void PutAway()=>Play(5);
    public void HidePaper(){ if(paper)paper.SetActive(false); }
}
