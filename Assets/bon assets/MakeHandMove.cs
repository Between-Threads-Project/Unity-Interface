using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

[System.Serializable]


public class MakeHandMove : MonoBehaviour
{
    public int Port = 5000;
    public class FingerDataMP
    {
        public float thumb1;
        public float thumb2;

        public float index1;
        public float index2;

        public float middle1;
        public float middle2;

        public float ring1;
        public float ring2;

        public float pinky1;
        public float pinky2;
    }
    UdpClient client;
    Thread receiveThread;

    FingerDataMP latestData = new FingerDataMP();

    public Transform thumb1Bone;
    public Transform thumb2Bone;

    public Transform index1Bone;
    public Transform index2Bone;

    public Transform middle1Bone;
    public Transform middle2Bone;

    public Transform ring1Bone;
    public Transform ring2Bone;

    public Transform pinky1Bone;
    public Transform pinky2Bone;
    Quaternion thumb1Start, thumb2Start;
    Quaternion index1Start, index2Start;
    Quaternion middle1Start, middle2Start;
    Quaternion ring1Start, ring2Start;
    Quaternion pinky1Start, pinky2Start;

    double lastPacketTime;
    public float timeout = 0.5f;

    void Start()
    {
        thumb1Start = thumb1Bone.localRotation;
        thumb2Start = thumb2Bone.localRotation;

        index1Start = index1Bone.localRotation;
        index2Start = index2Bone.localRotation;

        middle1Start = middle1Bone.localRotation;
        middle2Start = middle2Bone.localRotation;

        ring1Start = ring1Bone.localRotation;
        ring2Start = ring2Bone.localRotation;

        pinky1Start = pinky1Bone.localRotation;
        pinky2Start = pinky2Bone.localRotation;

        Debug.Log($"UDP Receiver started on port {Port}");

        client = new UdpClient(Port);

        receiveThread = new Thread(ReceiveData);
        receiveThread.IsBackground = true;
        receiveThread.Start();
    }

    void ReceiveData()
    {
        while (true)
        {
            try
            {
                IPEndPoint anyIP = new IPEndPoint(IPAddress.Any, 0);
                byte[] data = client.Receive(ref anyIP);

                string text = Encoding.UTF8.GetString(data);
                Debug.Log(text);

                FingerDataMP finger = JsonUtility.FromJson<FingerDataMP>(text);

                if (finger != null)
                {
                    latestData = finger;
                    lastPacketTime = System.DateTime.UtcNow.Subtract(System.DateTime.UnixEpoch).TotalSeconds;
                }
            }
            catch (System.Exception err)
            {
                Debug.Log("UDP Error: " + err.ToString());
            }
        } 
    }

    void Update()
    {
        double now = System.DateTime.UtcNow.Subtract(System.DateTime.UnixEpoch).TotalSeconds;

        if (now - lastPacketTime > timeout)
        {
            ResetHand();
            return;
        }

        MoveBone(thumb1Bone, latestData.thumb1);
        MoveBone(thumb2Bone, latestData.thumb2);

        MoveBone(index1Bone, latestData.index1);
        MoveBone(index2Bone, latestData.index2);

        MoveBone(middle1Bone, latestData.middle1);
        MoveBone(middle2Bone, latestData.middle2);

        MoveBone(ring1Bone, latestData.ring1);
        MoveBone(ring2Bone, latestData.ring2);

        MoveBone(pinky1Bone, latestData.pinky1);
        MoveBone(pinky2Bone, latestData.pinky2);
    }

    void MoveBone(Transform bone, float value)
    {
        
        if (bone == null) return;
        float angle;

        Quaternion target;
        
        
        if (bone == index1Bone || bone == index2Bone)
        {
            angle = Mathf.Lerp(-90f, 0f, value + .1f);
            target = Quaternion.Euler(0, 0, angle);
        }

        else if (bone == thumb1Bone || bone == thumb2Bone)
        {
            float new_value = value;
            if (bone == thumb2Bone)
            {
                new_value += .5f;
            }
            
            angle = Mathf.Lerp(-90f, 30f, new_value);
            target = Quaternion.Euler(angle, 0, 0);

            Quaternion startRot = GetStartRotation(bone);

            bone.localRotation = Quaternion.Lerp(
            bone.localRotation,
            startRot * target,
            Time.deltaTime * 12f
            );
        }

        else if (bone == pinky1Bone || bone == pinky2Bone)
        {
            angle = Mathf.Lerp(-90f, 10f, value +.2f);
            
            target = Quaternion.Euler(angle * 0.85f,-angle * 0.15f,0);
        }
        else if (bone == ring1Bone || bone == ring2Bone)
        {
            angle = Mathf.Lerp(-90f, 0f, value);
            target = Quaternion.Euler(angle, 0, 0);
        }

        else
        {
            angle = Mathf.Lerp(-90f, 0f, value+.1f);
            target = Quaternion.Euler(angle, 0, 0);
        }
        
        if (bone != thumb1Bone || bone != thumb2Bone)
        bone.localRotation = Quaternion.Lerp(
            bone.localRotation,
            target,
            Time.deltaTime * 12f
        );
    }
    void ResetHand()
    {
        ResetBone(thumb1Bone, thumb1Start);
        ResetBone(thumb2Bone, thumb2Start);

        ResetBone(index1Bone, index1Start);
        ResetBone(index2Bone, index2Start);

        ResetBone(middle1Bone, middle1Start);
        ResetBone(middle2Bone, middle2Start);

        ResetBone(ring1Bone, ring1Start);
        ResetBone(ring2Bone, ring2Start);

        ResetBone(pinky1Bone, pinky1Start);
        ResetBone(pinky2Bone, pinky2Start);
    }

    Quaternion GetStartRotation(Transform bone)
    {
        if (bone == thumb1Bone) return thumb1Start;
        if (bone == thumb2Bone) return thumb2Start;

        if (bone == index1Bone) return index1Start;
        if (bone == index2Bone) return index2Start;

        if (bone == middle1Bone) return middle1Start;
        if (bone == middle2Bone) return middle2Start;

        if (bone == ring1Bone) return ring1Start;
        if (bone == ring2Bone) return ring2Start;

        if (bone == pinky1Bone) return pinky1Start;
        if (bone == pinky2Bone) return pinky2Start;

        return Quaternion.identity;
    }

    void ResetBone(Transform bone, Quaternion startRot)
    {
        bone.localRotation = Quaternion.Lerp(
            bone.localRotation,
            startRot,
            Time.deltaTime * 6f
        );
    }

    void OnDestroy()
    {
        if (receiveThread != null)
            receiveThread.Abort();

        if (client != null)
            client.Close();
    }
}