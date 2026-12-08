## Pattern

Fixed-size sliding window over a sorted array.

## Key insight

Once elements are sorted, some best selection of `k` items is a block of `k` neighbours. Take any selection and start at its smallest element: the `k` neighbours beginning there end no later than the selection's largest element, so that block is no wider.

## Questions that lead there

1. If you pick a set of `k` numbers, which two determine the cost?
2. If those numbers were sorted, what happens if there are skipped numbers between the smallest and largest?
3. How can sorting convert a combination problem into a contiguous subarray problem?
4. What is the length of the window needed to capture `k` elements?

## Traps

- **Sliding over unsorted input:** Trying to slide a window of size k over an unsorted array without sorting first fails when optimal scores are scattered, as in `unsorted-window-trap`.
- **Using adjacent differences:** When k > 2, the spread between the highest and lowest in a window of size k is the difference between its endpoints rather than adjacent elements, as caught in `k-greater-than-two-trap`.

- **Missing the last window:** Stopping the loop one step early skips the final block of k neighbours; caught by `last-window-best`.

## Prerequisites

- Sorting arrays.
- Fixed-size sliding window patterns.
