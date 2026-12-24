## Pattern

Dynamic programming over distances. A reverse resets the speed, so what is left is the same question with a smaller distance.

## Key insight

`k` accelerations in a row stop at `2^k - 1`. A distance between two such spots has two kinds of plan. Overshoot, reverse and drive back the rest. Or stop one spot short, reverse, back up a little or not at all, reverse again, and drive on. The rest is always a smaller distance, and its answer is already known.

## Questions that lead there

1. Show `question`. If the car only accelerates, where can it stop, and after how many instructions?
2. The target lies between two of those places. How would you find the shortest program with no cleverness at all?
3. What must you know about the car to know what it can do next? Show `states`, then step through it.
4. Why is the first state taken at the target certain to be the shortest?
5. After an `R`, what is the car's speed? Does it matter what the speed was before?
6. So the car has just turned at 7, and the goal is 5. What question is left? Show `distances`, then step through it up to the end of distance 2.
7. The car could also stop short, at 3. What does it take to face forward again, and how far is left?
8. What if it backs up a little between the two reverses? Step through distances 4 and 5.
9. Every plan leaves a smaller distance. In what order should the boxes be filled?

## Traps

- **Overshooting and coming straight back.** Ask whether turning before the target could be cheaper. Let them run `overshoot-trap`.
- **Reversing twice at the same spot.** Ask what happens if the car backs up a step before the second reverse. Let them run `bounce-trap`.
- **Counting one reverse when stopping short.** The car needs two to face forward again. Let them run `example-1`.
- **In the search, never letting the car pass the target.** Ask where the shortest program for 12 turns. Let them run `twelve`.
- **In the search, remembering only the position.** The same place at another speed leads somewhere else. Let them run `example-3`.

## Prerequisites

- Powers of two, and why 1 + 2 + 4 is 8 - 1.
- Breadth-first search with a queue.
- Filling an array where each answer uses earlier ones.
