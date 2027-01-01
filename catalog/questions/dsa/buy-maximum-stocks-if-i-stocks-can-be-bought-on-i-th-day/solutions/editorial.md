## Look for the cheapest day each time

Late days let you buy more stocks. Cheap days make each stock cost less. Which should decide where the money goes?

Only the count of stocks matters, and every stock counts as one. So each purchase should use up as little money as possible. That means buying at the lowest price still on sale.

The day number only says when that price runs out. Day 4 sells four stocks, then we need another day.

So look over the days not used yet and find the lowest price. Two things cap what we buy there: the day's limit, and how many stocks the money left can pay for. Buy the smaller of the two. Then look again, until the lowest price left is more than we have, or every day is used.

The picture below runs this on the fourth example. Each cell is one stock on sale and shows its price. Watch the table at the bottom too: every round looks at the prices again.

<figure data-figure="look-each-time"></figure>

The answer is right, but the looking repeats. With `n` days there can be `n` rounds, and each looks at up to `n` prices. That is O(n²) time. For 3,000 days it is about 4.5 million looks. The list of unused days takes O(n) space.

## Cheapest days first

The prices never change while we buy. So there is no need to search for the lowest one again and again. Sort the days by price once, and the next day in line is always the cheapest one left.

Keep each day's number with its price when you sort. The number is the limit, and sorting moves the day to a new position.

The picture below shows the same stocks after the sort. Watch what stops each purchase: first the day's limit, then the money.

<figure data-figure="sorted-walk"></figure>

Taking the best choice in front of you, and never going back on it, is called a greedy algorithm.

### Why no plan buys more

Say we end with 7 stocks. They are the 7 cheapest ones on sale, so no other 7 cost less. An eighth costs at least as much as the dearest one we bought. The money left can't pay for it. So any 8 stocks cost more than the budget.

If the money never runs short, we buy every stock on sale, and nothing can beat that.

This works because every stock counts the same. If a stock on one day were worth more than on another, the lowest price might not be the best buy.

### The order that looks right

Buying as the days come is the tempting mistake. The picture below runs it on the same stocks. The dear first day takes its money before the cheap last day is reached.

<figure data-figure="day-order"></figure>

The test `falling` catches it too: that order gives 6, and the answer is 11.

Ignoring the limits fails on `cheap-day-trap`. All 1,000 coins go to the price of 1, but that day sells only one stock. The answer is 3.

### Cost

Sorting takes O(n log n) time, and the walk does constant work for each day. The sorted copy takes O(n) space. The budget doesn't matter, because a division says how many stocks the money can pay for. We never buy them one at a time.
