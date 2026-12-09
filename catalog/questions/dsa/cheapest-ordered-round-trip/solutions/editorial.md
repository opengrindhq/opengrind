## Try every pair of days

For each departure day `i`, try every later return day `j` and keep the smallest `departure_costs[i] + return_costs[j]`. Starting `j` at `i + 1` keeps same-day trips out. It is correct but checks about `n^2 / 2` pairs, which is about 5 billion for 100,000 days, so it is too slow for the largest inputs. `O(n^2)` time, `O(1)` space.

## Remember the cheapest departure so far

Fix the return day `j`. The allowed departures are days `0` to `j - 1`, and the best of them is simply the cheapest. So walk left to right and carry that cheapest departure in one variable. On each day `j`, first price the trip `cheapest + return_costs[j]`, then fold `departure_costs[j]` into `cheapest`. That order matters: folding first would let day `j` pair with itself.

Every valid trip is some `(i, j)` with `i < j`, and for its `j` the scan prices a trip at least as cheap, so the smallest total it sees is the answer. With fewer than two days there is nothing to price, so return `-1`. `O(n)` time, `O(1)` space.

## Remember the cheapest return still ahead

The mirror image: walk right to left, carry the cheapest return among days after `i`, and price `departure_costs[i]` against it before folding in `return_costs[i]`. Same `O(n)` time and `O(1)` space.

## Walkthrough

Example 1: `departure_costs = [4, 2, 7, 3]`, `return_costs = [6, 8, 1, 5]`. Start with `cheapest = 4` (day 0's departure).

| Day j | Trip priced | Best | Cheapest after folding in day j |
|---|---|---|---|
| 1 | 4 + 8 = 12 | 12 | 2 |
| 2 | 2 + 1 = 3 | 3 | 2 |
| 3 | 2 + 5 = 7 | 3 | 2 |

The answer is 3: leave on day 1 for 2, return on day 2 for 1.
