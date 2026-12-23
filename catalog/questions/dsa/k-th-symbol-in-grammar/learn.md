## Pattern

Tracing one item back to its source, one row at a time, in place of building every row.

## Key insight

Each symbol is a copy or a flip of one symbol in the row above, and its position says which. So climb from position `k` to row 1, and remember only whether the answer is the same as where we stand or its opposite.

## Questions that lead there

1. Show `question`. What does row 3 look like, and what is at position 2?
2. In each pair, how does the first symbol relate to the one it replaces? And the second?
3. Show `build-rows`, then step through it. How many circles did we fill to read one?
4. How long is row 30?
5. Look at the green circle in the last step. Which circles above it decide its symbol?
6. Position 6 hangs from which position? And position 5? What is the rule for any `k`?
7. How can you tell from `k` alone whether a circle is a copy or a flip?
8. Show `walk-up`. We don't know the symbol in the circle above. What can we still say about the answer? Step through it.
9. Two flips on the way: what do they do together?
10. How many steps does the climb take for row 30?

## Traps

- **Answering from odd or even alone.** Ask: "Position 3 is a copy. A copy of what?" Let them run `parity-trap`.
- **Flipping the wrong half.** Ask which symbol of a pair is the copy. Let them run `odd-flip-trap`.
- **Rounding the wrong way.** Ask which position is above position 1. It must be 1, not 0. Let them run `example-2`.

## Prerequisites

- A loop that makes a problem smaller at each step.
- Integer division, and odd and even numbers.
