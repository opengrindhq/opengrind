## Sort the prices, buy cheapest first

Every bar counts the same, but some use up far more coins than others. So the question is which bars to spend the coins on.

The simplest rule is to go through the bars as listed and buy each one the coins cover. The picture below runs it on example 4. Watch the coins after the first two bars.

<figure data-figure="listed-order"></figure>

The bars at 7 and 5 take all 12 coins, and four bars are left behind. A dear bar adds one to the count, just as a cheap one does, but it costs more.

So sort the prices from lowest to highest, and buy in that order while the coins last. The picture below runs this on the same bars. The last coin not crossed out shows how many are left.

<figure data-figure="price-order"></figure>

This time the same 12 coins buy 4 bars.

### Why no other choice wins

Compare groups of the same size. The four cheapest bars cost no more than any other four, and the five cheapest no more than any other five.

In the example, the five cheapest cost 15, which is over 12. So every group of five is over 12 too, and 4 is the most. Taking the best-looking choice each time and never undoing it is called a **greedy** algorithm.

### Cost

For `n` bars, sorting takes O(n log n) time, and the walk after it O(n). The sorted copy takes O(n) space.

## Count bars by price

Sorting compares bars with one another to find their order. Here that isn't needed. Prices are integers from 1 to 100,000, so each price can have its own slot in an array, already in order.

Go through the bars once and add one to the slot for each bar's price. Bars at the same price are alike, so a count is all we need. This is the first half of a **counting sort**. In the picture below, watch both bars at price 5 land in one slot.

<figure data-figure="count"></figure>

Now walk the prices from 1 up. At each price, two numbers limit what we buy:

- how many bars there are: `counts[price]`
- how many the coins cover: `coins // price`, rounded down

Buy the smaller number, then take away what they cost. The picture below continues the run. Watch price 5, where the coins cover one bar but there are two.

<figure data-figure="spend"></figure>

When the coins can't cover every bar at a price, fewer coins than that price are left. All later prices are higher, so the loop can stop.

It buys the same number at each price as the sorted walk did, so it is correct for the same reason.

### The traps

- **Stopping one price short.** The loop must include the highest price. With `costs = [1, 7]` and 8 coins, missing price 7 gives 1 and not 2.
- **All the bars at a price or none.** With `costs = [3, 3, 3]` and 7 coins, the coins don't cover all three bars, but they cover 2.
- **Forgetting the counter.** With 100 coins and one bar at price 2, the coins would cover 50 bars. There is only one to buy.

### Cost

Let `C` be the highest price. Counting reads each bar once, and the walk visits each price at most once. That is O(n + C) time. The counters take O(C) space.

With 100,000 bars and prices up to 100,000, that is a few hundred thousand steps. Sorting would need well over a million comparisons.
