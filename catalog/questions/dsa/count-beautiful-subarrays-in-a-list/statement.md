You get a list of whole numbers `nums`. A run is one or more numbers that sit next to each other in the list.

A move works inside one run. Pick two different positions of the run whose numbers both have bit `k` set in binary (bit 0 is the lowest), and subtract `2^k` from both. For example, one move on bit 1 turns 6, 6 into 4, 4.

A run is balanced when some number of moves, possibly none, brings all its numbers to 0. Each run is judged on its own, starting from the numbers in `nums`.

<figure data-figure="question"></figure>

Return how many runs of `nums` are balanced. Runs at different positions count separately. The answer can be too big for a 32-bit integer.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^6`
