# Campus Bikes

## Pairs grouped by distance

The rule is to take the closest free pair, breaking ties by worker index and then bike index. The fastest way to follow it is to list all the pairs in that order and go down the list, skipping any pair whose worker or bike is already taken.

Distances here are whole numbers from 0 to 1998, so the pairs can be grouped by distance without sorting. Fill the groups by walking the workers in order and, inside that, the bikes in order. Each group then already holds its pairs in worker-then-bike order, which is exactly the tie rule.

Take the workers at 0, 0 and 2, 1, and the bikes at 1, 2 and 3, 3. The pair worker 0 and bike 0 is 3 apart, worker 0 and bike 1 is 6 apart, worker 1 and bike 0 is 2 apart, and worker 1 and bike 1 is 3 apart. Walking up from distance 2, worker 1 takes bike 0. Then the distance-3 pair worker 0 and bike 1 is the only one left, so worker 0 takes bike 1. The answer is 1, 0.

Building the groups costs O(n * m) time and space, since every pair is looked at once. Walking the groups costs the same again. With n at most 1000 and m at most 1000, this is about a million pairs.
