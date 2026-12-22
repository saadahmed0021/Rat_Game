using UnityEngine;

public static class Item_Drop_Handler
{
    public static bool TryPosition(Rat_Controller rat,Food_Item_Data item,out Vector3 position)
    {
        position=default;
        var prefab=item.prefab;
        if(!prefab || !prefab.activeSelf || !prefab.TryGetComponent(out Carryable_Object source) ||
            !source.enabled || source.Food!=item || !prefab.TryGetComponent(out Rigidbody body) ||
            body.isKinematic || !body.detectCollisions || !prefab.TryGetComponent(out BoxCollider box) ||
            !box.enabled || box.isTrigger || prefab.GetComponentsInChildren<Collider>(true).Length!=1) return false;
        Vector3 scale=item.scaleUnitMesh ? item.size : prefab.transform.localScale;
        Vector3 half=Vector3.Scale(box.size,scale)*.5f;
        if(half.x<=0 || half.y<=0 || half.z<=0) return false;
        var mask=rat.data.environment;
        var up=Vector3.up;
        float height=Mathf.Max(rat.data.targetHeight,half.y+.012f);
        var origin=rat.transform.position+up*height;
        float reach=rat.data.radius+new Vector2(half.x,half.z).magnitude+.028f;
        const QueryTriggerInteraction ignore=QueryTriggerInteraction.Ignore;
        if(Physics.CheckBox(origin,half,Quaternion.identity,mask,ignore)) return false;
        for(int i=0;i<5;i++)
        {
            var dir=Quaternion.Euler(0,(i%2==0 ? 1 : -1)*((i+1)/2)*28,0)*rat.transform.forward;
            var end=origin+dir*reach;
            if(Physics.BoxCast(origin,half,dir,out _,Quaternion.identity,reach,mask,ignore)) continue;
            if(!Physics.Raycast(end,-up,out var hit,height+.035f,mask,ignore)
                || hit.normal.y<.985f || hit.rigidbody && !hit.rigidbody.isKinematic) continue;
            Vector3 spot=hit.point+up*(half.y+.003f);
            if(Physics.CheckBox(spot,half,Quaternion.identity,~0,ignore)) continue;
            bool supported=true;
            for(int j=0;j<4;j++)
            {
                var foot=hit.point+new Vector3((j%2==0?1:-1)*half.x,.012f,(j<2?1:-1)*half.z)*.85f;
                if(!Physics.Raycast(foot,-up,out var support,.022f,mask,ignore) ||
                    support.normal.y<.985f || support.rigidbody && !support.rigidbody.isKinematic) supported=false;
            }
            if(!supported) continue;
            position=spot-Vector3.Scale(box.center,scale);
            return true;
        }
        return false;
    }
}
