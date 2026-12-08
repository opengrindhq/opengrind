Each candy in a shop has a cost. You have a shop of candies, with their costs given in the array `costs`, and an integer `k`.

You buy the candies in purchases. One purchase pays for one candy and takes up to `k` other candies for free. A purchase takes exactly `k` free candies when at least `k` candies remain after the one you pay for. If fewer than `k` remain, it takes all of the remaining candies for free. Every candy must be paid for or taken free, exactly once.

You choose which candy each purchase pays for, and which candies it takes free.

Find the least total you can pay, and the most total you can pay, to get all the candies. Return them as `[minimum, maximum]`.

## Constraints

- `1 <= costs.length <= 10^5`
- `1 <= costs[i] <= 10^9`
- `0 <= k <= 10^5`
