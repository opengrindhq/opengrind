Two lists of single digits are given: `nums1` with `m` digits and `nums2` with `n` digits. Read each list from left to right as a number, one digit per place.

Pick exactly `k` digits in total, taking some from each list (all of them may come from one list). Join the picked digits into one new list of length `k`. Digits picked from the same list must keep their original order. Digits from the two lists may be woven together in any order.

Return the list that reads as the largest number. Two lists of the same length compare from left to right: the first place where they differ decides which one is bigger.

## Constraints

- `1 <= m, n <= 500`
- `0 <= nums1[i], nums2[i] <= 9`
- `1 <= k <= m + n`
