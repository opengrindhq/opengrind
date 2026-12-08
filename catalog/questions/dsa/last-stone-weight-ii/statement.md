You are given a list of stone weights, `stones`. On each turn, pick any two stones and smash them together. Call the lighter one `x` and the heavier one `y`. If `x` and `y` are equal, both stones are gone. Otherwise the lighter stone is gone, and the heavier one now weighs `y - x`.

Keep smashing until at most one stone is left. Return the smallest weight that the last stone can have. If no stone is left, return `0`.

## Constraints

- `1 <= stones.length <= 30`
- `1 <= stones[i] <= 100`
