You are given two lists of integers, `nums1` and `nums2`. Each is sorted from smallest to largest. Values can repeat, and one of the lists can be empty.

Return the median of all the numbers in both lists, taken together as one sorted list. When the count is odd, the median is the middle number. When it is even, the median is the average of the two middle numbers.

<figure data-figure="question"></figure>

An answer within 0.00001 of the true median counts as correct.

Your algorithm must run in O(log (m+n)) time, where m and n are the lengths of the two lists.

## Constraints

- `0 <= nums1.length <= 1000`
- `0 <= nums2.length <= 1000`
- `1 <= nums1.length + nums2.length <= 2000`
- `-10^6 <= each value <= 10^6`
