## Compare with the two ends

Take the widest pair the row can make, the first and the last house. If they differ, that pair is the answer, because no other pair is further apart.

If they match, the answer still reaches an end. Find the furthest house whose colour differs from the first house. That is the best pair that uses the first house. Then find the furthest house whose colour differs from the last house, which is the best pair that uses the last house. The larger of the two distances is the answer.

Why this works: take any pair `i < j` with different colours. If the colour of house 0 differs from house `j`, the pair (0, j) is at least as far apart. If not, house `i` must differ from house 0. Then either house `i` differs from the last house, and the pair (i, last) is at least as far apart, or the last house matches `i` and so differs from house 0, and the pair (0, last) is further still.

Walk through the first example, `colors = [5, 5, 2, 5, 5, 5]`.

| Check | Result | Distance |
|---|---|---|
| Furthest house from house 0 with a different colour | house 2 | 2 |
| Furthest house from the last house with a different colour | house 2 | 5 - 2 = 3 |

The larger distance is 3, so the answer is 3.

Complexity: two scans of the row give O(n) time and O(1) extra space.

Brute force is also fine here. With at most 100 houses, checking every pair is about 5,000 comparisons. It is correct, but the ends method does the same job with two short scans.
