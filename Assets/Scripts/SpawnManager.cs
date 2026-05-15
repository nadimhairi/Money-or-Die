using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private GameObject[] customers;
    [SerializeField] private float spawnInterval = 5f; // Time in seconds between spawns

    private float nextSpawnTime;

    [Header("Customer Setup")]
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private Transform chaseTarget;
    [SerializeField] private RectTransform trackArea; // For DealMiniGame setup
    [SerializeField] private RectTransform marker; // For DealMiniGame setup
    [SerializeField] private RectTransform successZone; // For DealMiniGame setup
    [SerializeField] private GameObject trackAreaObject; // For DealMiniGame setup
    [SerializeField] private Transform destroyPoint; // Point where customers will be sent to be destroyed
    [SerializeField] private TextMeshProUGUI statusText; // For DealMiniGame setup



    // Start is called before the first frame update
    void Start()
    {
        nextSpawnTime = Time.time + spawnInterval;
        if (trackAreaObject != null)
            trackAreaObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (customers.Length == 0) return;

        if (Time.time >= nextSpawnTime)
        {
            int index = Random.Range(0, customers.Length);
            GameObject spawned = Instantiate(customers[index], transform.position, Quaternion.identity);

            // Set up the customer with patrol points and chase target
            Customer customer = spawned.GetComponent<Customer>();
            DealMiniGame dealMiniGame = spawned.GetComponent<DealMiniGame>();
            if (customer != null)
            {
                customer.moneyAmount = Random.Range(10, 40); // Random money amount for the customer
                customer.patrolPoints = this.patrolPoints;
                customer.chaseTarget = this.chaseTarget;
                customer.destroyPoint = this.destroyPoint; // Set the destroy point to the spawn manager's position
            }

            if (dealMiniGame != null)
            {
                dealMiniGame.trackArea = this.trackArea;
                dealMiniGame.marker = this.marker;
                dealMiniGame.successZone = this.successZone;
                dealMiniGame.trackAreaObject = this.trackAreaObject;
                dealMiniGame.statusText = this.statusText;
            }

            nextSpawnTime = Time.time + spawnInterval;
        }
    }
}

