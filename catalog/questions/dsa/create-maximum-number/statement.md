You are given two lists of digits, `nums1` and `nums2`, and a number `k`.

Pick exactly `k` digits in total from the two lists and join them into one list. All of them may come from the same list. Digits picked from the same list must keep their order. Digits from the two lists may be mixed in any way.

<figure data-figure="question"></figure>

Read the joined list as a number, from left to right. Return the list of `k` digits that makes the largest number. It may start with zeros.

## Constraints

- `1 <= nums1.length, nums2.length <= 500`
- `0 <= nums1[i], nums2[i] <= 9`
- `1 <= k <= nums1.length + nums2.length`
