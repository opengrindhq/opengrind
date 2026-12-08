## Merge until the kth

Walk through both arrays from the front, the way a merge sort does. Each step takes the smaller front value and moves past it. Stop after `k` values. The last value taken is the answer. This is correct and easy to get right. It is O(k) time, because it walks through up to `k` elements, and O(1) space.

## Binary search for the cut

The first `k` elements of the merged array are some `i` elements from the shorter array and the other `k - i` from the longer one. Find that count `i` without walking through the values.

Swap the arrays if needed so that `a` is the shorter one. The cut with `i` elements from `a` is right when the last element taken from `a` is no bigger than the next element of `b`, and the last element taken from `b` is no bigger than the next element of `a`. Only the first test matters for the search. It gets harder as `i` grows, so search `i` between the smallest and largest counts that are possible. If the next element of `a` is smaller than the last element taken from `b`, take more from `a`. Otherwise take fewer.

Walk through example 1. Its arrays are `a` = 2, 3, 6, 7, 9 and `b` = 1, 4, 8, 10, with `k` = 5. Swapped, the shorter is 1, 4, 8, 10 and the longer is 2, 3, 6, 7, 9. The search settles on taking 2 from the shorter and 3 from the longer. The largest of those five is 6, the answer.

Time is O(log of the shorter length), since each step halves the range of counts. Space is O(1).
