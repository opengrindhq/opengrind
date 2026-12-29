Three stones sit on a line, at three different whole-number positions `a`, `b` and `c`. The positions can come in any order.

In one move, you pick up an outer stone, the lowest or the highest. You put it on a free spot strictly between the two outer stones. A free spot is a whole-number position with no stone on it. The middle stone can't be picked up.

<figure data-figure="question"></figure>

The game ends when the stones sit in three consecutive positions. No move is possible then.

Return `[least, most]`: the fewest moves and the most moves the game can take.

## Constraints

- `1 <= a, b, c <= 100`
- `a`, `b` and `c` are all different.
