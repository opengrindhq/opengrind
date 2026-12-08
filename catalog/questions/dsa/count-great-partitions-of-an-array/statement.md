Take an array of positive integers `nums` and an integer `k`. Split the elements into two groups. Each element goes into exactly one group, and a group can be empty. Group one and group two are different groups.

A split is great when the sum of each group is at least `k`.

Two splits are different when some element goes into a different group in one of them. Return the number of great splits, modulo `10^9 + 7`.

## Constraints

- `1 <= nums.length, k <= 1000`
- `1 <= nums[i] <= 10^9`
