public float speed = 5f;
public float mapBoundary = 100f;

void Move(Vector3 direction)
{
    transform.Translate(direction * speed * Time.deltaTime);
}

void MoveRight() 
{
    if (transform.position.x < mapBoundary) 
    {
        Move(Vector3.right);
    }
}

void MoveLeft() 
{
    if (transform.position.x > -mapBoundary) 
    {
        Move(Vector3.left);
    }
}