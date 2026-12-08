## Check every pair

Compare each entry with every later entry and keep the smallest squared distance. At 100,000 points that is about 5 billion pairs, so it is `O(n^2)` time and `O(1)` space. It is correct but too slow.

## Divide and conquer with a strip

Sort the points by x, then split the list in half at the middle point. Solve each half the same way, and let `best` be the smaller of the two answers.

A pair that crosses the split can only beat `best` if both of its points have an x gap from the middle line whose square is below `best`. Keep only those points, sort them by y, and for each one compare it with the next points while their y gap, squared, is still below `best`. Only a few points fit in a box that small, so each point needs only a constant number of comparisons.

Each level of recursion does linear work, plus a merge by y. The total is `O(n log n)` time and `O(n)` space for the sorted lists.

Walkthrough on example 1, `[[0, 0], [3, 4], [7, 1], [4, 2]]`. Sorted by x: (0, 0), (3, 4), (4, 2), (7, 1). The split is at x = 4. The left half gives 25 and the right half gives 10, so `best` starts at 10. Inside the strip, the points with x-gap squared below 10 are (7, 1), (4, 2) and (3, 4); (0, 0) is 16 away and is dropped. Sorted by y they are (7, 1), (4, 2), (3, 4). The pair (7, 1) and (3, 4) is 25 apart, and (4, 2) and (3, 4) is 5 apart. The answer is 5.
