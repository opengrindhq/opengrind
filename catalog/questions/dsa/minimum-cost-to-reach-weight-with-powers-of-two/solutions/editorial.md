## Cheapest cost for each total

You can buy any mix of items, and you may go past the weight. So it isn't clear which item to trust.

The best value per unit of weight looks safe, but it can overpay. Take `costs = [7, 3, 2, 9, 4]` and `min_weight = 50`. The item of weight 16 costs 4, the best value. Buying only that takes four of them, for 16. Three of them plus the item of weight 4 weigh 52 and cost 14.

We could try every item first, then every item again for the weight still missing, until nothing is missing. That finds the answer. But buying 1 then 2 leaves the same weight to reach as 2 then 1, and both get worked out. The number of orders grows exponentially with the weight.

### Buy one item last

What is left to reach is all that matters, not which items got us there. So keep one box for each weight, holding the lowest cost to reach that weight or more.

To fill a box, suppose we knew the last item bought. If it weighs 2, the items before it must reach the box's weight minus 2. The box for that smaller weight already holds the lowest cost. Add the last item's cost to it. We don't know which item is last, so we try each one and keep the cheapest.

An item can weigh more than the box needs. Then nothing is left to reach, and we read box 0, which costs nothing.

Step through the picture, which runs the first example. Each step fills the purple box, and the answer turns green. The blue boxes are the ones read, one for each item bought last. The arrow comes from the box the cheapest way uses, and the grid's purple line is the item it adds.

<figure data-figure="last-item"></figure>

Box 1 says 3, not 4. The item of weight 2 goes past 1, and it is still cheaper than the item of weight 1.

### Why nothing is missed

Take the cheapest purchase for a weight, and remove any one item. The rest must still reach the weight that is left. It can't be cheaper than that box says, or the box would hold the lower cost. So trying every item as the last one always includes the best purchase.

Every item weighs at least 1, so each box reads only boxes to its left. Filling from left to right means they are final before anything reads them. Filling from right to left reads boxes that still hold 0. On the first example that returns 3 instead of 9.

### The same item again

The box we read may already include the item we add. That is how one item gets bought many times. A near-miss lets each item be used only once. The picture below runs it on `costs = [5, 2]` with `min_weight = 6`.

<figure data-figure="single-use"></figure>

The two items weigh 3 together, so it finds no way to reach 6. The real answer is three items of weight 2, for 6.

Solving each smaller weight once and building on it is called dynamic programming. With items that can be reused, this problem is an unbounded knapsack.

### Cost

There are `min_weight` boxes to fill, and each tries all `n` items. That is O(n · min_weight) time, at most 300,000 sums here. The boxes and the two short lists of ways take O(n + min_weight) space.
