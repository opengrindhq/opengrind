## Try every order

The cheapest next leg can lead to an expensive one later. So we can't pick cities one at a time and be sure.

A tour is a loop, so calling city 0 its start loses nothing. What is left to choose is the order of the other cities. Try every order, add up its legs and the leg home, and keep the least total.

The picture below does this for the first example. From the third order on, watch the pink row.

<figure data-figure="every-order"></figure>

It is correct, because every tour is one of these orders. But there are `(N - 1)!` orders with `N` legs each. That is O(N!) time and O(N) space. Sixteen cities have about 1.3 trillion orders.

## Track visited sets

The orders 1, 2, 3 and 2, 1, 3 both end in city 3 with every city visited. They reach it for 16 and 20, and then both pay 6 to get home.

The same thing happens in the middle of a tour. **When two routes have visited the same cities and stand in the same city, they can finish in exactly the same ways.** So the cheaper one stays ahead, and the other can be dropped.

So keep one number for each pair: the set of visited cities, and the city we stand in. That pair is called a state. Its number is the cost of the cheapest route that reaches it.

In the picture below, each row is a set and each column is where we stand. Each step takes one row and extends its routes to every unvisited city. Watch for two routes that land in one box.

<figure data-figure="visited-sets"></figure>

The last row has the cheapest route ending in each city. The tour isn't closed yet, so the picture below adds each leg home.

<figure data-figure="leg-home"></figure>

The answer, 21, comes from the most expensive of the three routes. Only the total with the leg home can be compared.

### A set as a number

The code stores a set as a number called a bitmask: bit `i` is 1 when city `i` has been visited. The set {0, 1, 3} is `1011` in binary, which is 11. The bit for city 0 is on the right.

- `(mask >> nxt) & 1` asks whether a city is visited.
- `mask | (1 << nxt)` adds a city.

City 0 is always visited, so every set is an odd number.

### Why it's correct

Adding a city makes the number larger. So when the loop reaches a set, every shorter route into it has been tried, and its costs are final.

A dropped route can't hide the best tour. Swap in the cheaper route to the same state, keep the rest of the tour, and the total is no higher.

Solving each small state once and building on it is dynamic programming. This version for tours is known as the Held-Karp algorithm.

### Traps

- **Always taking the cheapest next leg.** On `greedy-trap` it goes 0, 1, 2, 3 and home for 23. The answer is 19.
- **Leaving out the leg home.** On `two-cities` that returns 6. The answer is 8.
- **Adding costs in 32 bits.** A tour of 16 cities can cost 16 × 10^9.

### Cost

There are `2^N` sets and `N` cities to stand in. Each state tries up to `N` next cities. That is O(2^N × N²) time and O(2^N × N) space. For 16 cities it is at most 17 million steps and about a million stored costs.
