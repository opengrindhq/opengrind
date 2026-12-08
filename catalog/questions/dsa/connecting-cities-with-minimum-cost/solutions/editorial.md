## Sort the roads, then add those that join groups

Think of each city as its own group at the start. Going through the roads from cheapest to dearest, a road is worth building only if it joins two different groups. A road between two cities already in the same group would close a loop and add cost for nothing. So take each road that joins two groups, and stop when the groups have merged into one. This is Kruskal's method.

A union-find structure answers "are these two cities in the same group?" and merges two groups, both in almost constant time. Sorting the roads costs `O(m log m)` for `m` roads, and the walk after it is nearly linear.

If the walk ends before `n - 1` roads are built, some city cannot be reached, and the answer is -1.

A slower idea scans every road for the cheapest one that joins two groups, then repeats. It is correct, but each scan takes `O(m)` and there are up to `n - 1` scans, so it is `O(n * m)`. With 200,000 roads, that is too slow.

Walk through example 1. The roads sorted by cost are 3 (1 to 2), 4 (2 to 3), 5 (3 to 4) and 10 (1 to 4). Take 3, which joins 1 and 2. Take 4, which joins 3 to that group. Take 5, which joins 4. That is three roads, `n - 1 = 3`, for a total of 12. The road of cost 10 is never reached.
