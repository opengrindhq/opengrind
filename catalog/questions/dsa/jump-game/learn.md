## Pattern

One pass that keeps the farthest index reached so far.

## Key insight

Standing on a reachable index reaches every index up to that index plus its value. So the farthest reach only grows as you walk. An index past the reach can never be stood on, so the walk can stop there. The answer is yes the moment the reach covers the last index.

## Questions that lead there

1. How would you check every jump from every place? Show places, then step through it. Which places get checked more than once?
2. Suppose the walk stands on index 2 of the second example. How far has it reached, and what does standing there add? Show reach, then step through it.
3. When does the walk have to stop? Step through reach until the cross appears. What makes an index unreachable?
4. Can a zero stop you if you never stand on it?
5. Once the reach covers the last index, is there anything left to check?
6. Why can one number, the farthest reach, stand in for all the places you have reached?

## Traps

- **Counting places you can't reach.** A jump from a place past the reach must not extend it. Let them run `unreachable-high`.
- **Giving up at every zero.** A zero blocks only the place it sits on, not the places a jump lands past it. Let them run `jump-over-zero`.
- **Forgetting that a zero at the start traps you.** With a zero first, no later value can matter. Let them run `zero-then-value`.

## Prerequisites

- Arrays and a single forward pass.
- Saying why a greedy choice is safe, at least informally.
