## Pattern

Sorting combined with a variable-size sliding window over interval overlaps.

## Key insight

A group of numbers can all become equal to a single value if and only if their shift ranges overlap, which occurs when the largest number minus the smallest number is at most 2 * k. Sorting eliminates the subsequence ordering constraint and turns the question into finding the longest subarray spanning at most 2 * k.

## Questions that lead there

1. If two numbers x and y both can change by at most k, what is the maximum difference between them that allows them to become equal?
2. Does the order of elements in nums prevent you from grouping any subset of elements together?
3. How does sorting the array simplify identifying groups whose maximum and minimum elements are within 2 * k?
4. How can two pointers maintain the longest contiguous slice of sorted values whose difference does not exceed 2 * k?

## Traps

- **Comparing the span with k instead of 2 * k.** Both numbers can move toward each other by k, allowing an initial gap of 2 * k. Check `double-k-span-trap`.
- **Applying sliding window without sorting first.** Subsequence elements do not have to be contiguous in the original input, so failing to sort misses valid groups. Check `subsequence-order-trap`.
- **Single-element arrays.** When an array has only one element, its beauty is 1 regardless of k. Check `single-element`.

## Prerequisites

- Sorting and the definition of a subsequence.
- Two-pointer sliding window technique.
