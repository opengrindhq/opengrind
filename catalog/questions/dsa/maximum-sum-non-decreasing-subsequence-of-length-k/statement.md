You are given a list of integers `nums` and an integer `k`.

Choose exactly `k` numbers from the list, keeping their order. They don't have to be next to each other. Each chosen number must be at least as large as the one chosen before it, so equal numbers may follow each other.

<figure data-figure="question"></figure>

Return the largest sum the chosen numbers can have. If no such choice exists, return -1.

Numbers can be negative, so the largest sum can be negative too, and `k` can be larger than the list.

## Constraints

- `1 <= nums.length <= 300`
- `1 <= k <= 300`
- `-10^4 <= nums[i] <= 10^4`
