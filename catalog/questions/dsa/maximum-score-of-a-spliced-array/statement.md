You have two arrays, `nums1` and `nums2`, of the same length `n`. Positions are numbered from 0.

You may make one swap or none. A swap picks two positions `left` and `right`, with `left <= right`, and exchanges the values in every position from `left` to `right`, inclusive, between the two arrays. The positions in the chosen stretch must be next to each other, with no gaps.

After the swap (or without one), the score is the larger of the two arrays' sums.

Return the largest score you can reach.

## Constraints

- `n == nums1.length == nums2.length`
- `1 <= n <= 10^5`
- `1 <= nums1[i], nums2[i] <= 10^4`
