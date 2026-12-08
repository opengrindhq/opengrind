Three stones sit on a line at three different whole-number positions `a`, `b` and `c`.

In one move, pick up one of the two outer stones (the lowest or the highest) and put it on an unused whole-number position strictly between the two outer stones. A stone can never land on another stone. The middle stone cannot be picked up, because it is not an outer stone.

The game ends when the stones sit in three consecutive positions. At that point no move is possible.

Return two numbers: the fewest moves the game can take, and the most moves it can take.

## Constraints

- `1 <= a, b, c <= 100`
- `a`, `b` and `c` are all different.
