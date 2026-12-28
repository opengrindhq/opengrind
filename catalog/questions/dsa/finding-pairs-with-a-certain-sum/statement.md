You are given two integer arrays, `nums1` and `nums2`. Write a class `FindSumPairs` that can change values of `nums2` and count pairs that make a total.

- `FindSumPairs(nums1, nums2)` stores the two arrays.
- `add(index, val)` adds `val` to the value at position `index` of `nums2`. It returns nothing.
- `count(tot)` returns how many pairs `(i, j)` have `nums1[i] + nums2[j] == tot`, with `nums2` as it is now. Here `i` is a position in `nums1` and `j` a position in `nums2`.

Two pairs are different when their positions differ, even if their values are the same. If no pair makes the total, `count` returns 0.

A test's first call makes the `FindSumPairs`. Then it calls its methods in order and checks what each call returns. The picture below shows the arrays and the calls of the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums1.length <= 1000`
- `1 <= nums2.length <= 10^5`
- `1 <= nums1[i] <= 10^9`
- `1 <= nums2[i] <= 10^5` at the start
- `0 <= index < nums2.length`
- `1 <= val <= 10^5`
- `1 <= tot <= 10^9`
- At most 1000 calls are made to `add` and to `count` each.
