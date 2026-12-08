## Try every smaller divisor

A prime has no divisor between 2 and itself. So for each value on a diagonal, try every number from 2 up to one less than the value. If nothing divides it, the value is prime. Keep the largest such value. This is correct, but a prime near 4 million needs millions of tries to be confirmed, so it does far more work than the next method.

## Test divisors up to the square root

Read the two diagonal cells of each row. A composite number always has a divisor no bigger than its square root, because any divisor above that root pairs with one below it, and the smaller one turns up first. So each value needs at most about 2,000 tries, even near 4 million.

Keep the best prime so far. Skip any value that cannot beat it, which saves many tests. Both cells of every row are read, so the anti-diagonal is never missed.

On the first example, `[[3, 8, 9], [4, 5, 2], [7, 6, 10]]`:

| Row | Main value | Prime? | Other value | Prime? | Best so far |
|---|---|---|---|---|---|
| 0 | 3 | yes | 9 | no | 3 |
| 1 | 5 | yes | 5 | yes | 5 |
| 2 | 10 | no | 7 | yes | 7 |

The answer is 7. The work is about 600 diagonal values, each tested up to its square root: O(n · √v) time, where n is the grid size and v the largest value, and O(1) extra space.
