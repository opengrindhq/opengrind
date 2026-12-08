## Simulate every power, then sort

The power of a number is the count of steps to reach 1. Work it out for each number in the range by running the rule, then sort the numbers by the pair (power, value). The answer is the entry at index `k - 1`.

This is correct, and at the limit of 1000 numbers it is fast enough: each chain is at most a couple of hundred steps long. Nothing here needs more than the plain rule.

## Memoize each power, then sort

Many chains run into one another. Once you know the power of 16, you know the power of every number whose chain reaches 16, one step more for each.

So keep a map from number to power, with 1 mapped to 0. To find a number's power, walk its chain and stop at the first number already in the map. Then go back along the walked path, giving each number one more step than the number after it.

Sort the range by (power, value) and return the entry at index `k - 1`. Sorting costs O(n log n), and the map keeps the power work to each distinct value once.

Walk through the first example, with lo = 1, hi = 6 and k = 3. The powers come out as 1 → 0, 2 → 1, 4 → 2, 5 → 5, 3 → 7, 6 → 8. The keys are worked out in order from 1 to 6. The chain of 3 is 3, 10, 5, 16, 8, 4, 2, 1, so its walk stops at 2, whose power is already in the map, and fills in the powers of 10, 5, 16, 8 and 4 on the way back. When 6 comes, its chain is 6, then 3, which is already in the map, so 6 gets power 8 with one step. The sorted list is 1, 2, 4, 5, 3, 6, and the entry at index 2 is 4.
