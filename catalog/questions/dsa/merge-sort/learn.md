## Pattern

Divide and conquer: split the list in half, solve each half, then combine the two results in one pass.

## Key insight

Two sorted lists can be merged in one pass. The smallest remaining value is always at the front of one of them, so each step settles one output value for good.

## Questions that lead there

1. What does a list with one value look like, and why is that enough to stop splitting?
2. Suppose both halves are already sorted. Where is the smallest value of the whole list?
3. Once you have taken that value, what is left to do?
4. How many levels of splitting does a list of `n` values have?
5. What happens to the values still waiting in one half once the other half is used up?

## Traps

- **Leaving values behind.** Ask: "When the left half runs out, which values are still waiting?" Let them run `two-in-order`.
- **A fixed end marker.** Ask: "What is the largest value this list can hold, and does your marker beat it?" Let them run `above-sentinel`, then `value-limits-small`.

## Prerequisites

- Recursion and the idea of a base case.
- Two positions walking through two arrays at once.
