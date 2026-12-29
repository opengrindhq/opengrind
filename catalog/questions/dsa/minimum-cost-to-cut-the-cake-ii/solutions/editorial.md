## Dearest cut first, counting the pieces it crosses

Every line has to be cut. What changes is how many times you pay for it, and that depends on the order.

### The simplest plan

Cut all the lines across, then all the lines down, and ignore the prices. The picture below does this on the first example. Beside the cake is a grid with one cell for each place where two lines cross. Watch the cells fill in the last two steps.

<figure data-figure="rows-first"></figure>

The total is 43, but the answer is 37. The dear 6 line went down through a cake already cut into four strips, so it was paid four times.

Trying every order would find the best one, but five lines already have 120 orders. We need a way to know which line goes next.

### What one crossing costs

Look at a single crossing, where the 2 line meets the 6 line. The picture below cuts them in both orders.

<figure data-figure="one-crossing"></figure>

A line starts as one cut. Each time it meets a line that was cut before it, it is broken into one more part, and that part is one more payment. So the total has two parts:

- every price once, which no order can change;
- at every crossing, the price of the line cut second.

**Cut the dearer line first, and the crossing costs only the cheaper price.** Two lines that run the same way never cross, so their order doesn't matter to each other.

### Cut the dearest line left

Sort both lists from largest to smallest. Then keep taking the larger of the two front prices. This is a greedy choice: take the best-looking step now and never go back.

We don't need the grid to count the payments. A line across is cut once in each strip that lies side by side, so its cost is its price times the number of vertical strips. A line down costs its price times the number of horizontal strips. Each cut then adds one strip of its own kind.

The picture below runs it on the same cake. Compare the grid with the first one.

<figure data-figure="dearest-first"></figure>

### Why no order does better

Each crossing must charge one of its two lines, so it costs at least the cheaper price. Going from dearest to cheapest reaches that lowest charge at every crossing at once. In the example, the five prices add up to 22 and the six crossings to 15, which makes 37.

When two prices are equal, either can go first. The crossing costs the same.

One trap is stopping when one list runs out. The lines left in the other list still have to be cut, once in every strip. In the first example the 1 line is still waiting when the last line across is done. Drop it and you return 33.

### Cost

Sorting the two lists takes O(m log m + n log n) time. The walk after it looks at each line once, which is O(m + n). The sorted copies take O(m + n) space.

The total can reach almost 10^13, when both sides are 100,000 and every price is 1,000. Keep it in a 64-bit integer.
