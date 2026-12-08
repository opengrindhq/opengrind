## Check every number

Write out every whole number from zero up to, but not including, 10 to the power `n`. For each one, look at its digits and count it if none repeats. The answer is the count.

This is correct and simple to write. But there are 10 to the power `n` numbers to look at: 100,000,000 for `n = 8`. That is far too many for the time limit. O(10^n × n) time, O(n) space for the digits of one number.

## Count by length

Count the numbers by how many digits they have, then add the counts.

- Zero is the only number outside the one-digit numbers 1 to 9 that has a single digit. Start the total at 1 for it.
- A number with `k` digits can't start with zero, so its first digit has 9 choices.
- Each later place can take any digit not used yet. The second place has 9 choices: the ten digits minus the first one, zero included. The third place has 8, and so on.

So the count for `k` digits is 9 × 9 × 8 × … with `k` factors. Each length adds that product to the total.

Walk through `n = 3`:

| Length | Choices | Count |
|---|---|---|
| zero | just the number 0 | 1 |
| 1 digit | 1 to 9 | 9 |
| 2 digits | 9 × 9 | 81 |
| 3 digits | 9 × 9 × 8 | 648 |

The total is 1 + 9 + 81 + 648 = 739.

Each length costs one multiplication, so the time is O(n) and the space is O(1).
