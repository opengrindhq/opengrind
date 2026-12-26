You are given a list of positive integers `nums` and a positive integer `k`. A group is a choice of positions in the list. It is *beautiful* when no two of its values differ by exactly `k`.

Return how many beautiful groups there are. The empty group doesn't count.

<figure data-figure="question"></figure>

Values may repeat. Two groups are different when they use different positions, even if their values are the same.

## Constraints

- `1 <= nums.length <= 18`
- `1 <= nums[i], k <= 1000`
