You have two lists of positive whole numbers, `nums1` and `nums2`, of the same length. Each position `i` has a gap: the size of the difference between `nums1[i]` and `nums2[i]`. The total is the sum of all the gaps.

You may change at most one value in `nums1`. Pick one position and copy into it the value found at some other position of `nums1`. Changing nothing is also allowed.

Find the smallest total gap you can reach, and return it modulo `1000000007`, since the total can be very large.

## Constraints

- `nums1.length == nums2.length`
- `1 <= nums1.length <= 10^5`
- `1 <= nums1[i], nums2[i] <= 10^5`
