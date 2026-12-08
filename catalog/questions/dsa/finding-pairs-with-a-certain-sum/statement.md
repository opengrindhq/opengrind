Start with two integer arrays, `nums1` and `nums2`. Build a structure that handles two kinds of request:

- `add(index, val)` adds `val` to the value at position `index` of `nums2`.
- `count(tot)` returns how many pairs `(i, j)` satisfy `nums1[i] + nums2[j] == tot`. Here `i` is a position in `nums1` and `j` is a position in `nums2`. Two pairs are different when their positions differ, even if their values are the same.

Implement the class `FindSumPairs`:

- `FindSumPairs(nums1, nums2)` stores the two arrays.
- `add(index, val)` applies the change to `nums2` described above.
- `count(tot)` returns the number of matching pairs described above.

## Constraints

- `1 <= nums1.length <= 1000`
- `1 <= nums2.length <= 10^5`
- `1 <= nums1[i] <= 10^9`
- `1 <= nums2[i] <= 10^5`
- `0 <= index < nums2.length`
- `1 <= val <= 10^5`
- `1 <= tot <= 10^9`
- At most 1000 calls are made to `add` and to `count` each.
