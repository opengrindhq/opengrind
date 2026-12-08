## Check every pair of people

Take each ordered pair of different people `x` and `y`. Apply the three rules: if none of them stops the request, count it. Checking all pairs is correct and simple, but with 20,000 people there are about 400 million pairs, so it is O(n^2) time and O(1) space.

## Count people per age, then add up allowed ages

People of the same age follow the same rules. So only the number of people at each age matters. There are only 120 ages, so keep a tally for each one.

For each age `x` that someone has, go through the ages `y` that `x` may ask. Each person of age `x` sends a request to each person of age `y`, so the pair of ages adds `count[x] * count[y]` requests. When `x` and `y` are the same age, a person cannot ask themselves, so take one off the count.

On the first example, `ages = [20, 18, 25]`, the tallies are 18: 1, 20: 1, 25: 1.

| Asker age `x` | Allowed `y` (above `x`'s limit, not older) | Requests |
|---|---|---|
| 18 | none (the limit is 16, and the only age in 17 to 18 is its own, a self-pair) | 0 |
| 20 | 18 (above 17) | 1 × 1 = 1 |
| 25 | 20 (above 19.5), and not 18 | 1 × 1 = 1 |

The total is 2. The loops cover at most 120 times 120 pairs of ages, so the time does not grow with the number of people: O(n) time to count, O(1) space.
