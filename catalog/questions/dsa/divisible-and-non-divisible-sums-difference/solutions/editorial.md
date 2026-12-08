## Check every number

Walk through the numbers from 1 to `n`. Keep one running total for the numbers `m` does not divide, and another for the numbers it does. Return the first total minus the second.

Each number is looked at once, so this is O(n) time and O(1) space. With `n` at most 1000, this is more than fast enough, and it is a good way to check the faster version.

## Add the multiples in one step

Start with the total of every number from 1 to `n`. Call the divisible sum `num2`. The non-divisible sum `num1` is the total minus `num2`. So the answer is `num1 - num2`, which is the total minus twice `num2`.

The numbers `m` divides are `m`, `2m`, `3m`, and so on. If `k` is `n // m`, there are `k` of them, and their sum is `m` times `1 + 2 + ... + k`. That short sum can be worked out in one step, so there is no loop.

Take `n = 9` and `m = 2`:

| Step | Value |
|---|---|
| Total from 1 to 9 | 45 |
| `k = 9 // 2` | 4 |
| Divisible sum, `2 × (1 + 2 + 3 + 4)` | 20 |
| Answer, `45 - 2 × 20` | 5 |

This is O(1) time and O(1) space.
