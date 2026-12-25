## Recompute all pairs after each query

One new road can shorten many trips at once, and it isn't clear which ones. The careful start is to assume nothing: after each road, work out every distance again.

Keep a grid with the distance from every city to every city. Fill in 1 for each road. Then let each city take a turn as a middle stop. If going through it is shorter for some pair, write the smaller number. This is the Floyd-Warshall algorithm.

The picture below runs it on four cities, first adding the road from 1 to 3, then the road from 0 to 2. Watch how little of the grid turns green, and how the second road wipes it all.

<figure data-figure="all-pairs"></figure>

Both answers are 2, and they are right, because every middle stop is tried for every pair. But we only wanted the top right cell. With 500 cities and 500 queries, this takes 62.5 billion tries. That is O(q × n³) time, and O(n²) space for the grid.

## One pass over the cities per query

We only need distances from city 0, so one row of numbers is enough. A tempting step is to lower just the city the new road lands on. The picture below tries that on five cities, adding the road from 2 to 4 and then the road from 0 to 2.

<figure data-figure="target-only"></figure>

It returns `[3, 3]`, but the answer is `[3, 2]`. The second road brings city 2 closer, and an earlier road leaves city 2 for city 4. So a gain has to travel on, along every road that leaves a changed city.

In what order should we pass it on? **Every road goes to a higher number. So when we reach a city from the left, every road into it has been tried, and its distance is final.** One pass from left to right is enough.

After each query, start with 0 for city 0 and a number too big to be real for the rest. Take the cities in order. For each road leaving a city, offer its target the city's distance plus 1, and keep the smaller number. The last city's distance is the answer.

The picture below adds the same two roads. Blue is the city being passed on and green is a distance that just got smaller. In the second pass, watch city 2 hand its gain to cities 3 and 4.

<figure data-figure="pass"></figure>

### Why it's correct

The last road of any trip to a city comes from a lower-numbered city. That city's distance was already final when it was offered. The pass tries every such road and keeps the smallest, so the city's own distance is right too. City 0 starts right, and the rest follow from left to right.

Working out each answer from smaller, finished answers like this is dynamic programming.

There is a second trap: counting the short roads after the new road's target. That also returns `[3, 3]` here, because it forgets that the first new road skips city 3.

### Cost

A pass looks at each city and each road once. There are `n - 1` short roads and at most `q` new ones, so the total is O(q × (n + q)) time. At the largest input that is about 375,000 road checks. The roads, the distances and the answers take O(n + q) space.
