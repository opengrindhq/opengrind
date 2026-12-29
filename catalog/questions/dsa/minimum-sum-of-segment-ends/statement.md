You get two lists of integers, `nums` and `targets`. Cut `nums` into exactly as many pieces as `targets` has values. Each piece is a run of neighbouring numbers with at least one number in it, and every number belongs to exactly one piece.

Count the pieces from the left, starting at 0. The bitwise AND of all the numbers in piece `t` must equal `targets[t]`. The AND of a single number is the number itself.

A piece is worth its last number. Return the least total worth of the pieces, or -1 if no cut works. The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^4`
- `1 <= targets.length <= min(nums.length, 10)`
- `1 <= nums[i] < 10^5`
- `0 <= targets[j] < 10^5`
