## Try every value as the target

Pick a target value. The cost of moving every position to it is the sum of each price times its distance from the target. The cheapest target is always one of the values already in `nums`, so trying each distinct value and keeping the smallest total is correct.

It is slow. With 100,000 distinct values, each check reads 100,000 positions, which is O(n²) time and O(1) space. The totals can also pass the range of a 32-bit integer, so they need 64-bit arithmetic.

## Find the price-weighted middle

Think of each price as a weight sitting on its value. Moving the target one step past a value changes the total: the positions on the side it moves away from each cost one step more, and the positions on the side it moves toward each cost one step less. The total stops falling at the point where half of all the price lies on each side. From there it only rises, so that point is the best target.

To find it, sort the positions by value and add up prices from the smallest value. The first value where the running total reaches at least half of all prices is the target. One more pass adds up each position's price times its distance from that target. Sorting costs O(n log n), and the rest is linear. The space is O(n).

Walkthrough on the first example, `nums = [4, 1, 7]` with `cost = [2, 5, 1]`. The total price is 8, so half is 4.

Trying every value gives these totals:

| Target | Cost |
|---|---|
| 4 | 5 × 3 + 1 × 3 = 18 |
| 1 | 2 × 3 + 1 × 6 = 12 |
| 7 | 2 × 3 + 5 × 6 = 36 |

With the sorted method, the positions in order of value are 1 (price 5), 4 (price 2), 7 (price 1). The running total is 5 at value 1, which is already at least 4, so the target is 1. The total cost is 12, the same as the cheapest row above.
