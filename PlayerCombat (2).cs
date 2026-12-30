using UnityEngine;

public enum ElementType { Fire, Water, Ice, Lightning }

public class PlayerCombat : MonoBehaviour
{
    public ElementType selectedElement = ElementType.Fire;
    public Transform castPoint;
    public float swordDamage = 28, magicDamage = 42, swordRange = 2.5f, swordRadius = 1.15f;
    public float attackCooldown = .42f, magicCooldown = 2.2f;
    float nextAttack, nextMagic;
    public void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetMouseButtonDown(0)) Attack();
        if (Input.GetKeyDown(KeyCode.Q)) CastElemental();
        if (Input.GetKeyDown(KeyCode.Alpha1)) selectedElement = ElementType.Fire;
        if (Input.GetKeyDown(KeyCode.Alpha2)) selectedElement = ElementType.Water;
        if (Input.GetKeyDown(KeyCode.Alpha3)) selectedElement = ElementType.Ice;
        if (Input.GetKeyDown(KeyCode.Alpha4)) selectedElement = ElementType.Lightning;
#endif
    }
    public void Attack()
    {
        if (Time.time < nextAttack) return;
        nextAttack = Time.time + attackCooldown;
        Vector3 center = transform.position + Vector3.up * 1.1f + transform.forward * (swordRange * .55f);
        foreach (Collider c in Physics.OverlapSphere(center, swordRadius))
        {
            if (c.transform.root == transform.root) continue;
            EnemyStats e = c.GetComponentInParent<EnemyStats>();
            if (e) e.TakeDamage(swordDamage);
        }
    }
    public void CastElemental()
    {
        if (Time.time < nextMagic) return;
        nextMagic = Time.time + magicCooldown;
        Vector3 start = castPoint ? castPoint.position : transform.position + Vector3.up * 1.2f + transform.forward;
        GameObject orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        orb.name = selectedElement + " Orb";
        orb.transform.position = start;
        orb.transform.localScale = Vector3.one * .55f;
        Collider col = orb.GetComponent<Collider>(); col.isTrigger = true;
        Rigidbody rb = orb.AddComponent<Rigidbody>(); rb.useGravity = false; rb.isKinematic = true;
        ElementalProjectile projectile = orb.AddComponent<ElementalProjectile>();
        projectile.element = selectedElement; projectile.damage = magicDamage;
        orb.transform.rotation = Quaternion.LookRotation(transform.forward);
        Renderer renderer = orb.GetComponent<Renderer>();
        Color color = selectedElement == ElementType.Fire ? new Color(1,.22f,.03f) :
            selectedElement == ElementType.Water ? new Color(.05f,.55f,1) :
            selectedElement == ElementType.Ice ? new Color(.45f,.9f,1) : new Color(.65f,.2f,1);
        renderer.material.color = color;
        Destroy(orb, 3.2f);
    }
    public void SelectFire() => selectedElement = ElementType.Fire;
    public void SelectWater() => selectedElement = ElementType.Water;
    public void SelectIce() => selectedElement = ElementType.Ice;
    public void SelectLightning() => selectedElement = ElementType.Lightning;
}
