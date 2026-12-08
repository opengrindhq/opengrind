Two lists of integers, `nums1` and `nums2`, are each sorted in non-decreasing order. Together they hold every number you must consider.

Return the median of all the numbers in both lists, as if they had been merged into one sorted list. With an odd count, the median is the middle number. With an even count, it is the average of the two middle numbers. A decimal answer is fine: an answer within 0.00001 of the true value counts as correct.

Your algorithm must run in O(log (m+n)) time, where m and n are the lengths of the two lists.

## Constraints

- `0 <= nums1.length <= 1000`
- `0 <= nums2.length <= 1000`
- `1 <= nums1.length + nums2.length <= 2000`
- `-10^6 <= each value <= 10^6`
