You get a list of integers, `nums`, and an integer `k`.

A pair is two numbers from two different positions in the list. Its gap is the larger number minus the smaller one.

Return how many different pairs have a gap of exactly `k`. Two pairs with the same two values are the same pair, so each counts once, however often its values repeat. If no pair has that gap, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^4`
- `-10^7 <= nums[i] <= 10^7`
- `0 <= k <= 10^7`
