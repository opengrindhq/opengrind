You have four integers: `zero`, `one`, `low` and `high`. Start with an empty binary string. Any number of times, you may append a block. A block is either `zero` copies of the character `0`, or `one` copies of the character `1`. Blocks can be chosen in any order and can repeat.

A good string is any string you can build this way whose length is between `low` and `high`, inclusive.

Return how many different good strings there are. The answer can be large, so return it modulo `10^9 + 7`.

## Constraints

- `1 <= low <= high <= 10^5`
- `1 <= zero, one <= low`
