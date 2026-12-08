You get a list of whole numbers `nums`. A run is any block of neighbouring entries, at least one entry long.

A run is balanced when you can set every entry in it to 0 by making moves, as many as you like. One move picks two different entries of the run that both have bit `k` set in their binary form (bit 0 is the lowest bit), then takes `2^k` away from each of the two. An entry that is already 0 needs no moves.

Return how many balanced runs there are in `nums`. The answer can be bigger than a 32-bit integer.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^6`
