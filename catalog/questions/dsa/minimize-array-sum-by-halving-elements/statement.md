You are given an array of positive integers `nums` and an integer `k`. Values can repeat.

One operation picks an element and replaces it with its half, rounded down. So 10 becomes 5, 5 becomes 2, and 1 becomes 0. The other elements stay as they are.

The picture below shows the first example.

<figure data-figure="question"></figure>

You may perform at most `k` operations, and you may pick the same element more than once.

Return the smallest possible sum of the array.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `0 <= k <= 10^5`
