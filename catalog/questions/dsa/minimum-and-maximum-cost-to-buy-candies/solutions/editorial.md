## Pay from one end, free from the other

Every purchase pays for one candy and lets others go free. The hard part is that there are so many ways to choose them.

The slow way is to try every plan: each candy you could pay for, with each set you could take free. Eight candies with `k = 2` already have 10,080 plans, and each extra candy multiplies that. We need a rule that picks the right plan without trying the others.

### What every plan shares

A full purchase uses up `k + 1` candies: one paid and `k` free. The last purchase may use up fewer. The picture below fills in one plan for eight candies. Watch how many rows it needs, not which candies are in them.

<figure data-figure="any-plan"></figure>

The number of purchases never depends on your choices. So every plan pays for the same number of candies, here three. That is the insight: **you can't change how many candies you pay for, only which ones**.

So no plan can cost less than the three cheapest together, or more than the three most expensive.

### Reaching both totals

Now we need plans that really reach those two limits. Put the costs in order first. Then the cheapest candy left is always at one end, and the most expensive at the other.

- **For the minimum,** pay for the cheapest candy left and take the `k` most expensive free.
- **For the maximum,** pay for the most expensive candy left and take the `k` cheapest free.

The picture below runs both on `costs = [1, 2, 3, 4]` with `k = 2`. In each row, watch the paid candies build up from one end while the free ones come off the other.

<figure data-figure="walk"></figure>

Taking the best-looking choice at each step, and never undoing it, is called a **greedy** algorithm.

### Why it's correct

In the first pass, a cheaper candy is never given away while a more expensive one is left. So the candies paid for are exactly the cheapest ones, as many as there are purchases. Every plan pays for that many, so none can cost less. The second pass is the same argument with the two ends swapped.

### The traps

**Leaving the costs in the order given.** Then the ends of the list say nothing about cost. The picture below runs the same two passes on `costs = [2, 9, 3, 7]` with `k = 1`.

<figure data-figure="shop-order"></figure>

It returns 11 and 10, but the answer is 5 and 16.

**Stopping when a full purchase no longer fits.** The candies left over still need a purchase. On `[1, 2, 3, 4]` with `k = 2`, stopping early returns 1 and 4, but the answer is 3 and 7.

If `k` is 0, nothing is ever free. Every candy is paid for, and both totals are the same.

### Cost

Sorting `n` costs takes O(n log n) time. Each pass takes O(n) at most, because every purchase moves at least one end inward. So the total is O(n log n) time. The sorted copy takes O(n) space.
