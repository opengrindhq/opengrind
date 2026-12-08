## Pattern

Split the work in two: how many digits come from each list. For each split, build the best picks from each list, then merge the two picks.

## Key insight

Once the count from one list is fixed, the best digits from that list come from dropping smaller digits that sit before a bigger one. Two picks then merge best by comparing what remains of each list, not just the next digit.

## Questions that lead there

1. Suppose only the first list may be used. How would you pick k of its digits?
2. Which list should the answer start from, and what decides it?
3. If you must take exactly `t` digits from one list, which ones should they be?
4. Reading left to right, what can you do with a smaller digit that comes before a bigger one?
5. Two picks are ready. Which one should give the next digit? What if the next digits are equal?

## Traps

- **Comparing only the next digit.** When the next digits are equal, look at what follows. Let them run `tie-tails-trap`.
- **Taking as many digits as possible from the list that starts bigger.** Ask whether a split in the middle could beat it. Let them run `start-bigger-trap`.

## Prerequisites

- Single passes with a stack.
- Comparing two lists from left to right.
