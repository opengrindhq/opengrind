## Pattern

Two sequences read side by side and merged into one. Index arithmetic does most of the work.

## Key insight

Take the two halves position by position: the value at index i of the first half, then the value at index i of the second half. Each half keeps its own order.

## Questions that lead there

1. In the answer, which slot does the first value of the second half go to?
2. Which two input positions does the first pair of answer values come from?
3. How does the pair of positions change from one turn to the next?
4. Could you write the answer one value at a time? What do you need to track?
5. Does the order inside each half matter, or only which values pair up?

## Traps

- **Reversing the second half.** Ask: "In the answer, what should follow the first value of the second half?" Let them run `second-group-trap`.
- **Sorting the values first.** Ask whether the halves still mean the same thing once sorted. Let them run `unsorted-small`.

## Prerequisites

- Index arithmetic.
- Reading two lists in step.
