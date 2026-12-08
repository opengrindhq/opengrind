## Pattern

One pass that cuts each time a running count goes back to where it started.

## Key insight

Cutting at the first balanced point is safe. Whatever is left is still balanced, so no later piece is lost by cutting early.

## Questions that lead there

1. What is the smallest a balanced piece can be?
2. Pick a cut point. How would you check that the piece before it is balanced without counting from scratch?
3. What single number could track L against R as you walk?
4. When that number is zero, what does it say about the piece so far?
5. Why is it never worse to cut at the first zero than at a later one?

## Traps

- **Counting letter changes.** Ask whether every change of letter finishes a piece. Let them run `alternating-four`.
- **Counting only pieces that end on R.** Ask what a piece that starts with R looks like. Let them run `rl-then-lr`.

## Prerequisites

- Walking a string with one index or a loop.
- Keeping a counter that goes up and down.
