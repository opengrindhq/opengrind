## Place the houses one by one

There are far too many placements to try them all. The two totals we want sit at the ends of that range, so we need a rule that leads straight to each end.

Start with one colony and let houses move in, one at a time. A new house gets a landline to every house already there. The picture below shows the cost of each arrival: 0, then 1, then 2, then 3.

<figure data-figure="joining"></figure>

So a colony is a pile of boxes numbered 0, 1, 2 and up. Filling a box costs its number. The total for a placement is the sum of its filled boxes.

Now both questions are about which boxes to fill.

- **Fewest:** fill the lowest numbers. Go round the colonies, so each house joins one that is no fuller than any other.
- **Most:** fill one box in each colony first, because none may stay empty. Then send every other house to the same colony.

The picture below does both on the first example, 7 houses in 3 colonies. Watch the left side fill row by row, while one column grows on the right.

<figure data-figure="deal"></figure>

### Why these are the two ends

For the fewest, there is one box of each number per colony: `n` zeros, `n` ones, and so on. We fill `m` boxes in all. Going round takes the `m` cheapest, so no placement can cost less.

For the most, take any placement and count one house in each colony first. They cost 0. The next house can find at most 1 house in its colony, the one after at most 2, then 3. The growing colony pays exactly that much every time, so no placement can cost more.

### Cost

Each house takes constant work, so this is O(m) time. The colony sizes take O(n) space.

## Split as evenly as possible

We don't need to place the houses to know the final sizes. The picture below fills the same boxes from the sizes alone.

<figure data-figure="heights"></figure>

**Fewest.** Let `q` be `m // n` and `r` be `m % n`. Every colony gets `q` houses, and `r` houses are left over. They go to `r` different colonies. So `r` colonies hold `q + 1` houses, and the other `n - r` hold `q`. The rule `h * (h - 1) / 2` gives the landlines for each size.

**Most.** One house goes to each of `n - 1` colonies. The big colony holds the rest, `m - n + 1` houses.

On the first example, `q` is 2 and `r` is 1. The fewest is 1 × 3 + 2 × 1 = 5. The big colony holds 5 houses, so the most is 5 × 4 / 2 = 10.

### The houses left over

It is easy to compute `q` and stop there. With 10 houses in 4 colonies, that counts four colonies of 2, which need 4 landlines. But 2 houses are still waiting. Each joins a colony of 2 and adds 2 more, so the answer is 8.

### Cost

A few sums give both totals, so this is O(1) time and O(1) space. The totals reach about 5 billion, so keep them in 64-bit integers.
