## Pattern

One pass that keeps the values still waiting for something bigger, and settles them as bigger values arrive.

## Key insight

If the waiting values are kept in decreasing order, a new value settles exactly the waiting values that are smaller than it. Those sit on top, so each value is handled once.

## Questions that lead there

1. For one value in nums1, what does its answer depend on in nums2?
2. A scan to the right works for each value. How many steps is that if the lists are long?
3. Walk nums2 once. When a value arrives, which earlier values does it answer?
4. Can you say anything about the order of the values still waiting?
5. Where do those earlier values sit in that order?
6. What does that let you do with each value as it is popped?

## Traps

- **First larger value anywhere.** Ask: "Must the larger value come after this one in nums2?" Let them run `greater-to-the-left`.
- **Settling one value per arrival.** Ask: "What if the new value is bigger than the last two waiting values?" Let them run `stacked-pops`.
- **No larger value at all.** Ask what the answer is when nothing to the right is bigger. Let them run `decreasing-run`.

## Prerequisites

- Lists and a single left-to-right pass.
- Maps from a value to an answer.
