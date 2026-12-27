A keypad lock has a code of exactly `n` digits. Each digit is from `0` to `k - 1`. You type one digit at a time, and the lock opens as soon as the last `n` digits typed match its code. So a code can open the lock in the middle of a longer string.

You don't know the code. Build one string that opens the lock whatever the code is. Every possible code of `n` digits must appear in it as `n` digits in a row.

The picture below shows such a string for `n = 3` and `k = 2`.

<figure data-figure="question"></figure>

Return a string with the fewest possible digits. If several are equally short, return any of them.

## Constraints

- `1 <= n <= 4`
- `1 <= k <= 10`
- `1 <= k^n <= 4096`
