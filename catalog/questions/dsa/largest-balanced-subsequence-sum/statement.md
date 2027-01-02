You are given a list of integers `nums`.

Choose one or more positions, and read them in increasing order. Their values form a subsequence. It is balanced when every two neighbouring chosen positions `p < q` satisfy this rule:

`nums[q] - nums[p] >= q - p`

So the rise from one chosen value to the next must be at least the distance between their positions. A single position is always balanced.

<figure data-figure="question"></figure>

Return the largest sum of values that a balanced subsequence can have. Values can be negative, so the sum can be negative too.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
