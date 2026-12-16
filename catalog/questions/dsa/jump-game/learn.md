## Pattern

Greedy reach: one pass that keeps the farthest point reachable so far.

## Key insight

A jump can be cut short, so the places you can reach form one unbroken block from the start. Only the block's far end matters. Each place inside it may push the end further, and a place past it can never be stood on.

## Questions that lead there

1. What is being asked? Show question. Which jumps are open from the start?
2. How would you try every jump from every place? Show visit, then step through it: each step fills one row of the grid of jumps. What keeps a place from being visited twice?
3. Look at the places seen. Can there be a gap among them? Show no-gaps and add its groups one at a time: the long jump, then the same jump cut short.
4. If there is no gap, what is the least you need to remember?
5. Suppose you stand on a place inside the block. What can it add? Show reach, then step through it. Why can the crossed jumps be skipped?
6. When does the walk have to stop? Show stuck, then step through it. What does the all-grey column say about the last place?
7. In reach, the walk stands on a 0 and still goes on. Why? When does a zero stop it, as in stuck?

## Traps

- **Counting places you can't reach.** A jump from a place past the reach must not extend it. Let them run `unreachable-high`.
- **Giving up at every zero.** A zero blocks only the place it sits on, not the places a jump lands past it. Let them run `jump-over-zero`.
- **Missing that a zero at the start traps you.** With a zero first and more places after it, no later value matters. Let them run `zero-then-value`.

## Prerequisites

- Arrays and a single forward pass.
- Saying why a greedy choice is safe, at least informally.
