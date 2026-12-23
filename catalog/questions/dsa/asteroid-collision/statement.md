You get a list of integers, `asteroids`: a row of asteroids in space, from left to right.

- The absolute value is the asteroid's size.
- The sign is its direction: a positive one moves right, a negative one moves left. All move at the same speed.

Two asteroids meet when the left one moves right, the right one moves left, and no asteroid is left between them. The smaller one is destroyed, and the bigger one carries on unchanged. If they are the same size, both are destroyed. Asteroids that move the same way never meet.

Return the asteroids that are left after every meeting has happened, in their original order. If none are left, return an empty list.

<figure data-figure="question"></figure>

## Constraints

- `2 <= asteroids.length <= 10000`
- `-1000 <= asteroids[i] <= 1000`
- `asteroids[i] != 0`
