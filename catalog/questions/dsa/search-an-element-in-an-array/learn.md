## Pattern

Searching a sorted array, once for each query.

## Key insight

Compare the query with the middle value. Because the array is sorted, that single comparison rules out one whole half. Repeating this on what remains finds the value, or shows it isn't there, in a few steps.

## Questions that lead there

1. If you scan the whole array for each query, how many comparisons is that for 100,000 values and 10,000 queries?
2. The values are in order. What does that tell you about where a query can sit?
3. Take the middle value. If the query is larger, which side of it could hold the query?
4. After one comparison, how much of the array is still left to check?
5. How many comparisons does it take to shrink the array down to nothing?

## Traps

- **Stopping one element early.** Ask whether the last element is ever compared. Let them run `last-element-query`.
- **Trusting the ends.** Lying between the smallest and largest value does not mean the array holds it. Let them run `gap-miss`.

## Prerequisites

- Reading and writing loops with indices.
- Comparing values to decide which side to keep.
