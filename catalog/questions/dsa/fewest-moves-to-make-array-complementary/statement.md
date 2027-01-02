You have an array `nums` of even length `n`, and an integer `limit`.

In one move you can replace any one value in `nums` with any integer from 1 to `limit`, both included.

Pair up the values from the two ends: `nums[0]` with `nums[n - 1]`, `nums[1]` with `nums[n - 2]`, and so on. The array is complementary when every pair adds up to the same total. You choose that total.

<figure data-figure="question"></figure>

Return the fewest moves needed to make the array complementary. If it is complementary already, return 0.

## Constraints

- `2 <= n <= 10^5`
- `n` is even
- `1 <= nums[i] <= limit <= 10^5`
