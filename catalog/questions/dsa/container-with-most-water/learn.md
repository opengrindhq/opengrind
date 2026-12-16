## Pattern

Two pointers from opposite ends, where each step safely throws one wall away.

## Key insight

The shorter end wall is finished once its widest tank is measured. Any partner closer in makes the tank narrower, and no taller.

## Questions that lead there

1. Show `question`. What decides how much water one tank holds?
2. How would you find the best pair with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs is that for 100,000 walls?
4. Which single tank is the widest? Show `finished-wall` up to the widest tank.
5. In that tank, which wall decides the height?
6. Pair that wall with any wall closer in. Can the tank get wider? Can it get taller?
7. So what can you say about every tank that uses that wall? Now show the finished wall.
8. What does that let you do next, and after that? Show `close-in`, then step through it.
9. What if the two end walls are the same height?

## Traps

- **Moving the taller wall.** Ask: "The short wall is still there. What limits the next tank?" Let them run `move-taller-trap`.
- **Picking the two tallest walls.** Ask whether a taller tank is always a bigger one. Let them run `tallest-pair-trap`.
- **Assuming the widest tank wins.** Let them run `outermost-trap`.
- **Stuck on equal heights.** Either end can be dropped. Ask why neither can do better with a closer partner.

## Prerequisites

- Arrays and a single pass over them.
- Saying why a greedy step is safe, at least informally.
