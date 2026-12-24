You are given a list of bombs on a plane. Bomb `i` is `bombs[i] = [x, y, r]`: its centre is at `(x, y)`, and its blast covers a circle of radius `r` around it.

When a bomb goes off, it sets off every bomb whose centre is inside its circle or exactly on the edge. Each of those bombs then does the same with its own circle, and so on.

<figure data-figure="question"></figure>

You set off one bomb by hand. Return the largest number of bombs that can go off in the end, counting the one you start with.

Two bombs may have the same centre.

## Constraints

- `1 <= bombs.length <= 100`
- `bombs[i].length == 3`
- `1 <= x, y, r <= 10^5`, all integers
