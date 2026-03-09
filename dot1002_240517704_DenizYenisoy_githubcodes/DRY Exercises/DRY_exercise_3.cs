private int health = 100;
private bool isInvulnerable = false; 

void TakeDamage(int damageAmount) 
{
    if (isInvulnerable) return;

    health -= damageAmount;
    if (health < 0) health = 0;
    
    Debug.Log("Health: " + health);
}

void TakePhysicalDamage(int amount) 
{
    TakeDamage(amount);
}

void TakeMagicDamage(int amount) 
{
    TakeDamage(amount);
}