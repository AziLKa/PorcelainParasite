using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class DogController : MonoBehaviour
{
    public enum DogCommand { None, Dig, Search, Fetch }



    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip SadSound;
    public AudioClip SearchingDogSound;
    public AudioClip VoiceOfTheDog;



    [Header("References")]
    public Transform player;
    public NavMeshAgent agent;
    public float interactionRange = 10f;
    public Transform itemHoldPoint;
    public float followDistance = 1f;

    private GameObject heldItem = null;
    private DogCommand currentCommand = DogCommand.None;
    private bool isBusy = false;
    private bool cancelCommand = false; // флаг отмены команды

    void Update()
    {
        // Отмена команды кнопкой Q
        if (Input.GetKeyDown(KeyCode.Q))
        {
            cancelCommand = true;
            //PlaySound(VoiceOfTheDog);
        }

        // Следование за игроком, если нет активной команды
        if (!isBusy)
        {
            FollowPlayer();
        }

        // Команды
        if (Input.GetKeyDown(KeyCode.Alpha1)) ExecuteCommand(DogCommand.Dig);
        if (Input.GetKeyDown(KeyCode.Alpha2)) ExecuteCommand(DogCommand.Search);

        // Перемещение предмета, если несёт
        if (heldItem != null)
        {
            heldItem.transform.position = itemHoldPoint.position;
        }
    }




    void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }




    void FollowPlayer()
    {
        float dist = Vector3.Distance(transform.position, player.position);

        if (dist > followDistance)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else
        {
            agent.isStopped = true;
            agent.ResetPath();
        }
    }

    void ExecuteCommand(DogCommand command)
    {
        if (isBusy) return;
        cancelCommand = false;

        switch (command)
        {
            case DogCommand.Dig:
                StartCoroutine(PerformDig());
                break;
            case DogCommand.Search:
                StartCoroutine(PerformSearch());
                break;
        }
    }

    IEnumerator PerformDig()
    {
        isBusy = true;
        GameObject nearestHole = FindNearestWithTag("Diggable");

        if (nearestHole == null)
        {
            Debug.Log("Ближайших ям не обнаружено");
            PlaySound(SadSound);
            isBusy = false;
            yield break;
        }

        agent.SetDestination(nearestHole.transform.position);
        while (!cancelCommand && (agent.pathPending || agent.remainingDistance > 1.5f))
            yield return null;

        if (cancelCommand)
        {
            Debug.Log("Команда копать отменена");
            yield return ReturnToPlayer();
            PlaySound(VoiceOfTheDog);
            yield break;
        }

        yield return new WaitForSeconds(2f);

        Debug.Log("Собака раскопала яму");
        PlaySound(VoiceOfTheDog);
        Destroy(nearestHole);

        yield return ReturnToPlayer();
    }

    IEnumerator PerformSearch()
    {
        isBusy = true;
        yield return new WaitForSeconds(1f);

        GameObject target = FindNearestWithTag("DogItem") ?? FindNearestWithTag("Diggable");

        if (target == null)
        {
            Debug.Log("Ближайших объектов для поиска не обнаружено");
            PlaySound(SadSound);
            isBusy = false;
            yield break;
        }

        agent.SetDestination(target.transform.position);
        Debug.Log("Собака ищет объект");
        audioSource.clip = SearchingDogSound;
        audioSource.Play();

        while (!cancelCommand && (agent.pathPending || agent.remainingDistance > 1.5f))
            yield return null;

        if (cancelCommand)
        {
            Debug.Log("Команда поиска отменена");
            audioSource.Stop();
            yield return ReturnToPlayer();
            yield break;
        }

        Debug.Log("Собака ждёт возле объекта");

        // Собака стоит возле объекта, пока игрок не подойдёт или пока не будет отмена
        while (!cancelCommand && Vector3.Distance(player.position, target.transform.position) > 2f)
            yield return null;
        audioSource.Stop();

        if (cancelCommand)
        {
            Debug.Log("Собака возвращается к игроку");
            yield return ReturnToPlayer();
            PlaySound(VoiceOfTheDog);
            yield break;
        }

        Debug.Log("Игрок подошёл к объекту");
        isBusy = false;
    }

    IEnumerator ReturnToPlayer()
    {
        agent.SetDestination(player.position);
        while (agent.pathPending || agent.remainingDistance > 1.5f)
            yield return null;

        isBusy = false;
        cancelCommand = false;
    }

    GameObject FindNearestWithTag(string tag)
    {
        GameObject[] objects = GameObject.FindGameObjectsWithTag(tag);
        GameObject nearest = null;
        float minDist = Mathf.Infinity;

        foreach (var obj in objects)
        {
            float dist = Vector3.Distance(transform.position, obj.transform.position);
            if (dist <= interactionRange) // только в зоне видимости
            {
                // проверка доступности пути
                NavMeshPath path = new NavMeshPath();
                if (agent.CalculatePath(obj.transform.position, path) && path.status == NavMeshPathStatus.PathComplete)
                {
                    if (dist < minDist)
                    {
                        minDist = dist;
                        nearest = obj;
                    }
                }
            }
        }

        return nearest;
    }
}
