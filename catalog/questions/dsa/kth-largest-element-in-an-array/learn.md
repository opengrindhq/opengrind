## Pattern

Find one place in an order without ordering everything. Keep only what can still matter.

## Key insight

A value smaller than the k largest seen so far can never be the answer, so it can be dropped at once. Only the smallest of the k kept values needs to be easy to reach.

## Questions that lead there

1. What does the kth largest value mean when the array has repeats?
2. What is the cost of sorting everything, when you need one value?
3. As you go through the array, which values could still end up in the answer?
4. Of the values you are keeping, which one decides whether a new value gets in?
5. How do you find that one value quickly, and replace it?

## Traps

- **Counting distinct values.** Ask whether a repeated value takes one place or several. Let them run `trap-duplicates`.
- **Off-by-one index.** Ask which index holds the second largest value in a sorted list that starts at zero. Let them run `one-off-index`.
- **Filling the heap wrongly.** Ask what should happen while fewer than k values are kept. Let them run `two-values-k-two`.

## Prerequisites

- Sorting and what it costs.
- Priority queues or heaps: reading the smallest value and replacing it.
