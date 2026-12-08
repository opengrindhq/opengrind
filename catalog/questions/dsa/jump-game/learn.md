## Pattern

One pass that keeps the farthest point reached so far.

## Key insight

Standing on a reachable place lets you reach every place up to that place plus its value. So the farthest reach only grows as you walk, and the answer is yes the moment it covers the last position. A place beyond the reach can never be stood on, so the walk can stop there.

## Questions that lead there

1. How would you check every jump from every place? Which places get checked more than once?
2. Suppose you have walked to index 3. How far could you have reached so far, and what does standing on index 3 add?
3. When does the walk have to stop? What makes an index unreachable?
4. Can a zero stop you if you never stand on it?
5. Once the farthest reach covers the last position, is there anything left to check?
6. Why can one number, the farthest reach, stand in for all the places you have reached?

## Traps

- **Counting places you can't reach.** A jump from a place past the reach must not extend it. Let them run `unreachable-high`.
- **Giving up at every zero.** A zero blocks only the place it sits on, not the places a jump lands past it. Let them run `jump-over-zero`.
- **Forgetting that a zero at the start traps you.** With a zero first, no later value can matter. Let them run `zero-then-value`.

## Prerequisites

- Arrays and a single forward pass.
- Saying why a greedy choice is safe, at least informally.
