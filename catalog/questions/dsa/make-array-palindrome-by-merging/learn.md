## Pattern

Two pointers from both ends, where a mismatch forces one end to change and the walk keeps moving inward.

## Key insight

When the two ends differ, the smaller one has to grow, and the only way to grow it is to merge it with its neighbour on the inside. That merge is forced, so it is always safe. When the ends match, both can be dropped for free.

## Questions that lead there

1. What must be true of the two end elements before the array can be a palindrome?
2. If they already match, does the rest of the array need any change at the ends?
3. If they differ, which one can ever become equal to the other?
4. Which neighbour can that end merge with, and what happens to the array length?
5. Is there any choice besides that one merge? Does the middle change the answer?
6. So what should the walk do at each step?

## Traps

- **Always merging the left end.** Ask: when the ends differ, which one has to change? Let them run `trap-left`.
- **Counting a matching pair as a merge.** Ask: when the ends already match, does anything need merging? Let them run `pair-equal`.
- **Keeping merged sums in 32-bit integers.** Ask how large a merged value can get. Let them run `overflow`.

## Prerequisites

- Arrays and index arithmetic.
- Saying why a greedy step is safe, at least informally.
