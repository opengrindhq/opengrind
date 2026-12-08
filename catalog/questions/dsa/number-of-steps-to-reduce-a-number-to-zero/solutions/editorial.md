## Follow the rule

Keep applying the rule until the number reaches zero, and count each step. An even number halves. An odd number drops by one, and that always makes it even, so the next step is a halving. Each halving cuts the number in half, so the loop is short: for any number up to a million there are at most about 40 steps. Time is O(log n) and space is O(1).

Walk through `10`:

| Current | Rule | Next | Steps so far |
|---|---|---|---|
| 10 | even, halve | 5 | 1 |
| 5 | odd, subtract one | 4 | 2 |
| 4 | even, halve | 2 | 3 |
| 2 | even, halve | 1 | 4 |
| 1 | odd, subtract one | 0 | 5 |

The answer is 5.

There is also a closed form. Each halving drops one binary digit, and each one bit costs one subtraction. So the count is the bit length minus one, plus the number of one bits. For 10 (binary 1010) that is 3 + 2 = 5. The loop is easier to trust, and it runs just as fast at this size.
