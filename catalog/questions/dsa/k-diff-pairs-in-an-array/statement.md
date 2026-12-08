You get a list of integers, `nums`, and an integer `k`.

A pair counts when it is two numbers taken from two different positions in the list, and their gap is exactly `k`. The gap is the difference with the sign ignored. Two pairs are the same pair when they hold the same two values, so each pair of values counts once, however many times it appears in the list.

Return the number of different pairs that have gap `k`.

## Constraints

- `1 <= nums.length <= 10^4`
- `-10^7 <= nums[i] <= 10^7`
- `0 <= k <= 10^7`
