float timer = 5f;
bool isCooldown = true;

void Update() 
{
    if (isCooldown) 
    {
        timer -= Time.deltaTime;
        
        if (timer <= 0f) 
        {
            isCooldown = false;
            timer = 5f;
        }
    }
}