# Learning-journal
My journal of what I learned.

# 12/11/2026 / Enemies behaviour
I have coded two kind of enemy behaviours. One is a simple patrol where the enemy patrol to point A, where there is a hit box that will turn
back patrol to point B, doing the same and staying a loop, patrolling an area. The second one, is a enemy follow, the enemy will have an range
in this range when the player reach it with the tag "player" the enemy will start following them until they get off of the range. It was the first
coding a gizmo, since I didn't even knew about it. Still need to think where I can use this in other codes.

here is a screenshot of it and part of the code where I used gizmo:
<img width="1582" height="630" alt="image" src="https://github.com/user-attachments/assets/f343aec1-16ac-40b1-8b62-eeae55028896" />

```cs
 private void OnDrawGizmosSelected()
 {
     Gizmos.color = Color.green;
     Gizmos.DrawWireSphere(transform.position, lineOfSite);
 }
```

# 24/11/2026 to 25/11/2026 / Player movement
I had coded the basics of a player movement script for a 2d two direction game, like walk left to right and jump, also having a tag for
Ground so the script know when the player cant jump anymore. In the script there is also the animation of walking, idle and jumping. To
test if the animations were working I made some simple sprites and animation of a simple black ghost:

<img width="857" height="488" alt="image" src="https://github.com/user-attachments/assets/96644ed1-796f-423d-94b2-257c0ae91961" />

It was the first time I coded an animation for jumping, it was easy when I understood the how to code animation from the video of the 
recoded lesson.

# 08/12/2026 to 09/12/2026 / Player attack an enemy health
# Enemy health
At first I wanted to do a RPG level up system, but I notice I would need a lot more of components for it to work and some coding that
I didn't still know how to do. So I decided to do an attacking code for the player. For this I also needed a enemy health system, that
i knew how to do since I already coded health system before, I did a simple script where the enemy has 5 health, a variable called "dead"
where if the health goes <= than 0 the enemy is destroyed.
# Attacking
For the attack, I made a box for the attack range, where it only appears when 
the player click the attack bottom. I did player attack once, but it was different from this one, it was too long and too messy, I prefer
this code I did with the help of my teacher. It is way cleaner and simplier.

<img width="580" height="92" alt="image" src="https://github.com/user-attachments/assets/26760208-5544-49fd-aec0-58c73a353db2" />


<img width="1552" height="512" alt="image" src="https://github.com/user-attachments/assets/a9135100-a118-48fb-a80c-286fea468082" />

# 08/12/2026 / changing player movement script and camera follow.
# player movement (change)
When I made the attacking script, I had a problem that the box collider of it wasn't turning when the player turned to the left.
So I changed the player movement script, took out the spriteRenderer, making the gameobject rotate when I go left or right, with this
the box collider will change directions aswell. At first I tried "transform.Rotate" but it was rotating again and again. With the help
of a classmate I manage to understand the different between "transform.Rotate" and "transform.rotation = Quaternion.Euler".

```cs

        if (desiredMovement.x > 0)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
            animator.Play("Walk", -1);
        }


        if (desiredMovement.x < 0)
        {
            transform.rotation = Quaternion.Euler(0, -180, 0);
            animator.Play("Walk", -1);
        }
```

# Camera follow
Follow the video of a simple code for the camera follow, it was fast and easy to understand. Just needed to use transform.position
with a [SerializeField] for the player transform.
