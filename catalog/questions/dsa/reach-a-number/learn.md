## Pattern

Walk the running totals up, and check the gap at each step.

## Key insight

Flipping a move of length L changes the total by 2L, so the gap between the total and the target has to be even. The first total that reaches the target is not always the one that works.

## Questions that lead there

1. Pick a small target and list every way to reach it. What do the moves have in common?
2. If every move goes right, how far do you get after k moves? Which targets can you never reach that way?
3. What does flipping one move do to the total? By how much does it change?
4. So which gaps can flipping fix, and which can't?
5. Once the total is big enough, how many more moves might you need to try?

## Traps

- **Stopping at the first big enough total.** The gap may be odd. Let them run `trap-twelve`.
- **Forgetting that a negative target is a mirror image.** Let them run `trap-minus-twelve`.

## Prerequisites

- Sums of consecutive integers.
- Why a flip changes a total by twice the flipped move's length.
