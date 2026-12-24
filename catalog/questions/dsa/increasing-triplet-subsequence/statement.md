You get a list of integers, `nums`. Decide whether three of them rise from left to right.

That means three different positions, in order, where the first value is less than the second and the second is less than the third. Return `true` if there are three such values, and `false` if not.

<figure data-figure="question"></figure>

The three values don't need to sit next to each other. Equal values don't count as rising. Values can be negative. A list with fewer than three values has no such three, so the answer is `false`.

Can you do it in one pass over the list, keeping only a few numbers?

## Constraints

- `1 <= nums.length <= 5 * 10^5`
- `-2^31 <= nums[i] <= 2^31 - 1`
