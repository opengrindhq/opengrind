## Pattern

A fixed-size block that slides along the list, judged by a counter that is kept as it slides.

## Key insight

A block of size k is good exactly when its last k values each step up by one. That is the same as saying the count of such steps ending at its last value is at least k. The counter for one position is built from the position before it, so one pass answers every block.

## Questions that lead there

1. What does it take for a block to score its largest value?
2. How many neighbouring pairs must you check for each block?
3. Do neighbouring blocks share most of their pairs?
4. If you know how many steps in a row ended at the previous value, what can you say about the next one?
5. When does that count reset, and what does a reset mean for the blocks that include this value?

## Traps

- **Counting equal neighbours as going up.** Ask what the step between two equal values is. Let them run `equal-steps-trap`.
- **Checking only the ends of a block.** Ask what the middle values are doing. Let them run `ends-only-trap`.
- **Accepting any rise.** Ask whether a jump from 3 to 5 is one step. Let them run `ascending-gap-trap`.

## Prerequisites

- Reading a list with an index and comparing neighbours.
- Keeping a running count that is updated on each step.
