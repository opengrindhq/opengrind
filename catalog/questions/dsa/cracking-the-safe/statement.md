A keypad lock has a code made of exactly `n` symbols. Each symbol is a digit from `0` to `k - 1`. The lock watches what is typed one symbol at a time, and it opens as soon as the last `n` symbols typed match its code. So a code can open the lock in the middle of a longer string of typing.

Build one string of symbols that opens the lock for every possible code. Each possible code of `n` digits must show up as `n` consecutive symbols somewhere in the string.

Return such a string with the fewest possible symbols. If several strings have the fewest symbols, return any of them.

## Constraints

- `1 <= n <= 4`
- `1 <= k <= 10`
- `1 <= k^n <= 4096`
