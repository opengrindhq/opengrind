## Shortest trips from each city, one at a time

For each city, find the shortest trip to every other city. Start from that city and relax every road, going round the whole list of roads `n - 1` times. This finds every shortest trip, since a shortest trip uses at most `n - 1` roads. Count the cities within the threshold, then repeat for the next city.

This is correct and fast enough at these limits, but it does more work than needed. Each round costs `m` steps and there are `n - 1` rounds per city, so time is O(n² m). The table below finds every pair at once with three loops, and it gives the same counts.

## Distances between every pair

A shortest trip can pass through any city. So fill a table `dist[i][j]` with the road lengths, `0` on the diagonal, and infinity where there is no road. Roads run both ways, so fill both sides.

Then let each city `k` in turn be a stop. For every pair `i`, `j`, if going from `i` to `k` and then from `k` to `j` is shorter than the current `dist[i][j]`, keep the shorter one. After all cities have had a turn, every entry is the length of the shortest trip.

Now count, for each city, the entries within the threshold, not counting the diagonal. Keep the city with the smallest count. Use `<=` so that a later city with the same count replaces the earlier one, which returns the largest tied number. Time is O(n³) and space is O(n²).

Take `n = 4` with roads `0-1` of length 2, `1-2` of length 3 and `2-3` of length 1, and a threshold of 3. The shortest trips are `0-2` of length 5, `0-3` of length 6 and `1-3` of length 4. City 0 reaches only city 1, city 1 reaches cities 0 and 2, city 2 reaches cities 1 and 3, and city 3 reaches only city 2. Cities 0 and 3 tie with one neighbour, so the answer is 3.
