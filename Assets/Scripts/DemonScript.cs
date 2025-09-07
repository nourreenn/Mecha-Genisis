using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

public class DemonScript : Agent
{
    public GameObject Target;
    private Rigidbody rb;
    public float speed = 5;

    void Start()
    {
        rb = this.GetComponent<Rigidbody>();
    }
    public override void OnEpisodeBegin()
    {
        this.transform.localPosition = new Vector3(19, 5f, 4);
        Target.transform.localPosition = new Vector3(Random.value * 40 - 20, 0.5f, Random.value * 40 - 20);
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(this.transform.localPosition);
        sensor.AddObservation(Target.transform.localPosition);
        sensor.AddObservation(rb.velocity);

    }
    public override void OnActionReceived(ActionBuffers actionBuffers)
    {
        Vector3 agentMovement = Vector3.zero;
        agentMovement.x = actionBuffers.ContinuousActions[0];
        agentMovement.z = actionBuffers.ContinuousActions[1];

        rb.AddForce(agentMovement * speed);

        float distanceToTarget = Vector3.Distance(this.transform.localPosition, Target.transform.localPosition);
        //if (distanceToTarget < 1.5f)
        //{
        //    SetReward(1.0f);
        //    EndEpisode();
        //}
        //if (this.transform.localPosition.y < 0)
        //{
        //    SetReward(-1.0f);
        //    EndEpisode();
        //}
    }
    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var continousActionsOut = actionsOut.ContinuousActions;
        continousActionsOut[0] = Input.GetAxis("Horizontal");
        continousActionsOut[1] = Input.GetAxis("Vertical");
    }
}
