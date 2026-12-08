## Pattern

Two positions moving forward through two sorted lists. Each step drops one value that can no longer match.

## Key insight

Both lists go up. If the value at one position is smaller than the value at the other, nothing further along the other list can match it. So that value is finished, and its position can move on. The first equal pair is the smallest common value.

## Questions that lead there

1. Write the pair check out loud. How many comparisons is that for 100,000 values in each list?
2. Take the first value of each list. If they differ, what do you know about the smaller one?
3. Which value can you safely drop when the two values differ?
4. When the two values are equal, could a smaller common value still come later?
5. When can you stop?

## Traps

- **Matching by position.** Ask: "Do matching values sit at the same index in both lists?" Let them run `same-position-trap`.
- **Checking only the first value.** Ask what happens when the first value of nums1 is missing from nums2. Let them run `first-value-trap`.
- **Moving both positions on a mismatch.** Ask whether the larger value could still match something in the other list. Let them run `shared-at-end`.
- **Stopping too early.** Ask what should happen when each list holds a single value. Let them run `single-match`.

## Prerequisites

- Arrays, and a single pass over them.
- Why a greedy step is safe, at least informally.
