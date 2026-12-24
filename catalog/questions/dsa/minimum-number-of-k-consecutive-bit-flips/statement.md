You have a list of bits, `nums`, and a number `k`. In one move, you pick any `k` consecutive bits and flip each of them: `0` becomes `1`, and `1` becomes `0`. A block may overlap blocks you flipped before.

<figure data-figure="question"></figure>

Return the fewest moves that turn every bit into `1`. If no moves can do that, return `-1`.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= k <= nums.length`
- Each entry in `nums` is `0` or `1`.
