## Pattern

A greedy walk with one running count: cut each time the count returns to zero.

## Key insight

A cut can only go where the letters read so far hold as many L as R. So cutting at every such place gives the most pieces.

## Questions that lead there

1. Show `question`. What is the shortest piece you could cut off the front?
2. After that cut, are the letters that are left still balanced? Why?
3. How would you check the next piece as it grows, without reading it again after every letter?
4. What one number could go up for an L and down for an R? What does zero mean?
5. Show `walk`, then step through it. Before each step, ask whether a piece can end there.
6. In the second piece the number goes below zero. Is anything wrong?
7. Suppose you skip one zero. What happens to the number of pieces? Show `other-plans` for the skipped zero.
8. Could any plan cut where the number isn't zero? Show the next part of `other-plans`.
9. So why can no plan have more pieces than ours? Show the last part.

## Traps

- **Counting letter changes.** Ask whether every change of letter finishes a piece. Let them run `alternating-four`.
- **Counting only pieces that end on R.** Ask what a piece that starts with R looks like. Let them run `rl-then-lr`.

## Prerequisites

- Walking a string one letter at a time.
- Keeping a count that goes up and down.
