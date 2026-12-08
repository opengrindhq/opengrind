Two inputs arrive: a list of integers `nums`, and a positive number `k`. We look for subsequences that follow a rule about their neighbors.

A subsequence keeps the order of `nums`, but it may drop any values. Take a subsequence and look at each pair of neighboring values, adding the two together and taking the remainder after division by `k`. The subsequence is accepted when every one of those remainders is the same. A subsequence with one or two values is accepted automatically.

Report how many values the longest accepted subsequence holds.

## Constraints

- `2 <= nums.length <= 10^3`
- `1 <= nums[i] <= 10^7`
- `1 <= k <= 10^3`
