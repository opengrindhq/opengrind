## Recompute all pairs after each query

After each query, rebuild the shortest distance between every pair of cities. Start from the roads that exist, then try every city as a middle stop. The answer is the distance from city 0 to the last city. This is O(q * n^3) time, and with 500 cities and 500 queries it does far too much work, so it is too slow at the limits.

## One pass over the cities per query

Every road goes from a city to a higher-numbered one. So if we visit the cities in order, each city's distance is final by the time we reach it. Keep the roads that leave each city. After each query, start with distance 0 at city 0 and every other city at a large value. Then walk through the cities in order, and for each road leaving a city, set the target's distance to the city's distance plus one if that is smaller.

Each query costs one pass over the cities and roads, so the total is O(q * (n + q)) time and O(n + q) space. At the limits that is a few hundred thousand steps.

Walkthrough on the third example, `n = 6` and queries `[0, 3]`, then `[3, 5]`. After the first road, city 3 is at distance 1, city 4 at 2 and city 5 at 3, so the answer is 3. After the second road, city 5 can be reached from city 3 in 2 steps, so the answer drops to 2.
