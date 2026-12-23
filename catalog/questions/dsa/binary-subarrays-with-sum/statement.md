You get a list `nums` that holds only 0s and 1s, and an integer `goal`. A stretch is one or more numbers that sit next to each other in the list, also called a subarray. Count the stretches whose numbers add up to exactly `goal`, and return that count.

Stretches at different positions count separately, even when they hold the same numbers. If no stretch adds up to `goal`, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 3 * 10^4`
- `nums[i]` is either `0` or `1`.
- `0 <= goal <= nums.length`
