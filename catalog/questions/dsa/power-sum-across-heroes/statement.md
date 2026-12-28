You are given a list of integers, `nums`, where `nums[i]` is the strength of hero `i`.

A group is any choice of one or more heroes. Two heroes with the same strength are still two different heroes, so groups that use different positions count as different.

The power of a group is the square of its strongest hero's strength, times its weakest hero's strength. In a group of one, that hero is both the strongest and the weakest.

Return the sum of the powers of all the groups, modulo `10^9 + 7`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
