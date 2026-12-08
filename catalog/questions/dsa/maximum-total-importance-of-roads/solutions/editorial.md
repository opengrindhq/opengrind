## Try every assignment of values

Each assignment gives every city a different value from 1 to `n`, and there are `n!` of them. For each one, add the two values at the ends of every road and keep the largest total. This is correct, since the best assignment is one of them. But `n!` grows far too fast: even 12 cities already give about 479 million assignments. Time is O(n! · m), space O(n).

## Count roads, then give the largest values to the busiest cities

A city's value is added once for every road that touches it. So the total is the sum, over all cities, of the city's value times its number of roads. The values are fixed as 1 to `n`, so the best way to pair them is to match the largest values with the largest counts. Put the cities in order of their road counts and hand out the values in that order: 1 to the city with the fewest roads, up to `n` for the one with the most.

This is correct because swapping a larger value onto a city with more roads never lowers the total. Time is O(n log n) to sort the cities, plus O(m) to count the roads. Space is O(n).

Walkthrough on `n = 4` with roads `0-1`, `1-2`, `2-3`. The road counts are 1, 2, 2, 1. Sorted from fewest to most, the cities are 0, 3, 1, 2. They take the values 1, 2, 3, 4. The total is 1 × 1 + 2 × 1 + 3 × 2 + 4 × 2 = 17, which matches the best total found by trying every assignment.
