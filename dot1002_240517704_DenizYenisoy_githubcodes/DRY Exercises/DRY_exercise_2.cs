public AudioClip jumpSound;
public AudioClip shootSound;
private AudioSource audioSource;

void Start()
{
    audioSource = GetComponent<AudioSource>();
}

void PlaySound(AudioClip clipToPlay) 
{
    audioSource.clip = clipToPlay;
    audioSource.Play();
}

void Jump() 
{
    PlaySound(jumpSound);
    rb.velocity = Vector2.up * jumpForce;
}

void Shoot() 
{
    PlaySound(shootSound);
    Instantiate(bullet);
}