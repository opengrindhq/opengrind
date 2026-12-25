You have `nums`, a list of `n` integers, and `multipliers`, a list of `m` integers, where `m <= n`.

You take exactly `m` turns. On turn `i`, counting from 0:

- Take the value at the front or at the back of what is left of `nums`. It is then gone.
- Multiply it by `multipliers[i]`, and add the product to your score.

<figure data-figure="question"></figure>

Your score starts at 0. Return the largest score you can have after all `m` turns.

Values and multipliers can be negative, so the largest score can be negative too. When `m < n`, some values are never taken.

## Constraints

- `1 <= m <= 300`
- `m <= n <= 10^5`
- `-1000 <= nums[i], multipliers[i] <= 1000`
