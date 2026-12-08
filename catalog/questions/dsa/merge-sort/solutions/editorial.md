## Insertion sort

Take the values one at a time and slide each one left past the larger values already placed. The result is correct, but it is not merge sort, and a value can slide past nearly every value before it. That is `O(n^2)` time and `O(1)` extra space. With 50,000 values it is too slow for the large tests.

## Merge sort, top down

Split the list at `mid = len(nums) // 2`. Sort each half the same way, until a piece has one value; a single value is already sorted. Then merge the two sorted halves. Keep a position in each half. Compare the two front values, copy the smaller one to the output, and move that position on. When one half runs out, copy the rest of the other half.

Every value is copied once per level of splitting, and a list of `n` values has about `log n` levels: `O(n log n)` time. The output needs a buffer of up to `n` values: `O(n)` extra space.

## Walk through

Take `[9, -2, 7, 3, 3, 0]`. The halves are `[9, -2, 7]` and `[3, 3, 0]`. Sorting them gives `[-2, 7, 9]` and `[0, 3, 3]`. Now merge. `-2` comes from the left, then `0` from the right, then the two `3`s from the right. The right half is now used up, so the rest of the left, `7` and `9`, is copied. The result is `[-2, 0, 3, 3, 7, 9]`.

## About the tests

The tests check only the output. A built-in sort would pass them too. The point of the question is the method, so write merge sort.
