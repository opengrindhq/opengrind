## Pattern

Count how often each value appears, then read off the values that count wrongly.

## Key insight

When the values are the numbers 1 to n, the position of each value can serve as its counter. Every slot is either hit once (fine), hit twice (the repeat) or never hit (the missing number). One pass fills the slots and a second pass reads them.

## Questions that lead there

1. If every number from 1 to n appeared once, what would each count be?
2. Which counts can be wrong in this list, and in which direction?
3. How could you store one counter per possible value?
4. Once the counters are filled, what does a counter of zero tell you?
5. What about a counter of two?
6. Does the largest value need a counter too?

## Traps

- **Taking the first gap after sorting.** Ask: "What does a repeated number do to the numbers after it?" Let them run `dup-first`.
- **Stopping one short of the largest value.** Ask: "Which value is the last one that has to be checked?" Let them run `missing-top`.

## Prerequisites

- Arrays and index arithmetic.
- Counting with a list of counters.
