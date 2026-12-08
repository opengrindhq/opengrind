You are given two lists, `nums1` and `nums2`. Each list holds distinct whole numbers in strictly increasing order.

A path moves through one list at a time, always forward. It starts at the first number of `nums1` or of `nums2`. Whenever the path reads a number that also appears in the other list, it may jump across to the other list at that same number and carry on from there. It may jump any number of times, or never. The path keeps reading until it has passed the last number of the list it is on. Each number on the path counts once, so a shared number is not added again after a jump.

The score of a path is the sum of the numbers on it. Find the largest score of any path, then return it modulo `1000000007`.

## Constraints

- `1 <= nums1.length, nums2.length <= 10^5`
- `1 <= nums1[i], nums2[i] <= 10^7`
- `nums1` and `nums2` are strictly increasing.
