using UnityEngine;

// ЗАДАНИЕ 4.3.4 (БОНУС). Делитель: умирая, распадается на две маленькие копии.
public class SplitterEnemy : Enemy
{
    public int generation = 0;     // 0 — большой, 1 — маленький (маленькие не делятся)

    protected override void Die()
    {
        // 1) Если generation == 0 — создайте 2 копии:
        //    for (int i = 0; i < 2; i++)
        //    {
        //        GameObject copy = Instantiate(gameObject, transform.position + Random.insideUnitSphere, transform.rotation);
        //        copy.transform.localScale = transform.localScale * 0.6f;
        //        SplitterEnemy s = copy.GetComponent<SplitterEnemy>();
        //        s.generation = 1;
        //        s.health = 1;
        //    }
        // 2) Затем base.Die();

        base.Die();
    }
}
