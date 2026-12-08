You are given an array of positive integers, arr, and a positive integer, target.

Pick two subarrays of arr. A subarray is a run of neighbouring values. Each of the two must add up to exactly target. The two may touch, with one ending right where the other starts, but they may not share any position.

Return the smallest possible total length of the two subarrays. If no such pair exists, return -1.

## Constraints

- 1 <= arr.length <= 10^5
- 1 <= arr[i] <= 1000
- 1 <= target <= 10^8
