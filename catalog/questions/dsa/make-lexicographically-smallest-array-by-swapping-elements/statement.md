You are given a list of positive integers `nums` and a positive integer `limit`.

In one swap, you pick any two positions in the list and exchange their values. The swap is allowed only if the two values differ by at most `limit`. You may swap as many times as you like, or not at all.

Return the lexicographically smallest list you can reach. To compare two lists, find the first position where they differ. The list with the smaller value there is the smaller one.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `1 <= limit <= 10^9`
