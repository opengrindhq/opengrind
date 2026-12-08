## Pattern

Repeated passes that fix one slot at a time, where each pass scans what is left.

## Key insight

After pass k, the first k slots hold the k smallest values in order, and no later pass touches them. So each pass only needs the smallest value among what is left, and one swap places it.

## Questions that lead there

1. After the first pass, which value is certainly in its final place?
2. Which positions does the next pass have to read?
3. Why does one swap per pass keep the front sorted?
4. How does the scan length change from one pass to the next?

## Traps

- **Scan stops one short.** Ask: "Does your scan ever look at the last value?" Let them run `trap-last-smallest`.
- **Returning a new list.** Ask: "After your function returns, what does the caller's list hold?" Let them run `descending-pair`.

## Prerequisites

- Loops with indices and bounds.
- Swapping two values with a temporary.
