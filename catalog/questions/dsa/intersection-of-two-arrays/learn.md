## Pattern

Membership checks: remember one list in a structure that answers "is it here?" fast, then test the other list against it.

## Key insight

Checking whether a value is in a plain list takes a full scan. Checking it in a set takes about one step. Build the set once from one list, and the work drops from every pair of values to a single pass.

## Questions that lead there

1. For one value from the first list, how many comparisons does a scan of the second list take?
2. How many values are there in each list? Is that many scans fast enough?
3. What could you build once that makes each membership check cheap?
4. Which list should go into that structure, and which one should you walk?
5. A shared value can appear many times. How do you make sure it is listed once?

## Traps

- **Repeats in the answer.** Ask what the answer should look like when a shared value appears twice in the first list. Let them run `repeat-trap`.
- **Range ends.** Ask how many slots a table needs for values from 0 to 1000. Let them run `value-limits`.

## Prerequisites

- Lists, and a single pass over one.
- What a set is, and that checking membership in one is quick.
