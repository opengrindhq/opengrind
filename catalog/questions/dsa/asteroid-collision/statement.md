Asteroids drift along a straight line of space. Each one is an integer. Its size is the absolute value of the number, and its sign gives its direction: a positive number moves right, and a negative number moves left. Every asteroid moves at the same speed.

Two asteroids meet only when the left one moves right, the right one moves left, and nothing sits between them. Asteroids moving in the same direction never meet. When two asteroids meet, the smaller one is destroyed. If they are the same size, both are destroyed. An asteroid that survives a meeting carries on and may meet others.

Given the asteroids in order from left to right, return the asteroids that remain after every meeting has happened. Keep them in their original left-to-right order.

## Constraints

- `2 <= asteroids.length <= 10000`
- `-1000 <= asteroids[i] <= 1000`
- `asteroids[i] != 0`
