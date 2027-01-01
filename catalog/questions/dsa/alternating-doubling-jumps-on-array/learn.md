## Pattern

Simulation: follow the rules round by round, with a linear scan outward in each round.

## Key insight

Reading outward from the current index, the first match is the nearest. Every jump doubles the value you stand on, so there are at most 25 rounds and plain scanning is fast enough.

## Questions that lead there

1. Show `question`. The first round looks left. Which value are you looking for, and where is it?
2. What changes in the array before you move?
3. What must you remember from one round to the next?
4. How would you find the nearest match with no cleverness at all? Show `every-index`, then step through it.
5. In the first round there are two matches on the left. Which one do you take, and why?
6. Which of the grey values didn't need reading?
7. Where should you start reading, so that you can stop at the first match? Show `nearest-first`, then step through it.
8. Read out the values you stood on, round by round. What do you notice?
9. Values start at a million at most. How many rounds can there be?
10. So what does the whole walk cost for 100,000 values?

## Traps

- **Adding `x` before working out the target.** Ask: "Which value do you double, the one before the change or after?" Let them run `add-first-trap`.
- **Scanning from the far end of the array.** The first match met is then the farthest. Let them run `nearest-match`.
- **Forgetting to flip the direction.** Let them run `four-rounds`.
- **Adding `x` when the walk stops.** The last round finds nothing, so it changes nothing. Let them run `no-left-match`.
- **Searching the original array.** A value raised earlier can be the match later. Let them run `walk-back`.

## Prerequisites

- Looping over an array in both directions.
- Powers of two, and how fast doubling grows.
