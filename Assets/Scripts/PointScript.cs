using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoinScript : MonoBehaviour
{
    public GameObject player;

    void Start()
    {
        if (player == null)
        {
            Debug.LogError("❌ Variabel 'player' belum di-assign di Inspector!");
            return;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject == player)
        {
            PlayerScript ps = player.GetComponent<PlayerScript>();
            PointsManagerScript pms = GetComponentInParent<PointsManagerScript>();

            if (ps == null)
            {
                Debug.LogError("❌ PlayerScript tidak ditemukan!");
                return;
            }

            // Tambah poin
            ps.point += 1;
            Debug.Log("🎯 Poin saat ini: " + ps.point);

            // Jika poin sudah mencapai target
            if (ps.point >= pms.TotalListPoin())
            {
                StartCoroutine(DestroyAllWithDelay(0.1f)); // Gunakan coroutine untuk delay
            }
            else
            {
                Destroy(gameObject); // Hancurkan poin jika belum mencapai target
            }
        }
    }

    IEnumerator DestroyAllWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        // Hancurkan player dan poin
        // Destroy(player);
        Destroy(gameObject);

        Debug.Log("✅ Permainan selesai! Player dan Poin dihancurkan.");
    }
}
