## Add up every way

One item from each of four lists means every choice multiplies the others. With 300 items in each list, there are 300 × 300 × 300 × 300 = 8.1 billion ways to buy.

The simplest plan adds up each one. Use four nested loops, one for each list, and count the totals that are at most the budget.

The picture below runs this on the last example. The grid has one cell for each way to buy. Its row is a pants and a shirt, and its column is shoes and a skirt. Each step adds up one row.

<figure data-figure="every-way"></figure>

It is correct, because every way is added exactly once. But it takes O(n⁴) time, where n is the longest list. It keeps only the count, so the space is O(1). We need to count many ways without adding up each one.

## Sort the pair sums and count with two pointers

Look at the grid again. Every cell in a row starts with the same pants and shirt. So only their sum matters, not which two items made it. The same is true of the shoes and the skirt in a column.

That turns four lists into two. The left sums hold every pants plus every shirt. The right sums hold every pair of shoes plus every skirt. The picture below builds both and sorts them.

<figure data-figure="pair-sums"></figure>

The two 5s both stay. They cost the same, but they are different pairs of items, so each one counts.

Now take the left sums from the cheapest up. A left sum leaves some room in the budget: `budget - first`. Every right sum that is at most this room makes one way to buy.

Here is why sorting helps. **As the left sum grows, the room never grows.** So a right sum that costs too much now will cost too much for every later left sum. We can drop it for good.

Keep a marker `j` on the most expensive right sum that may still fit. For each left sum, move `j` down while its right sum is more than the room. Then `right[j]` fits, and so does everything before it. That is `j + 1` ways, counted in one go.

In the picture below, watch the crosses. Dropping one right sum strikes out its column in every row that is left.

<figure data-figure="count-rows"></figure>

Two positions that each move in only one direction, one up `left` and one down `right`, are called two pointers. When `j` runs off the front, even the cheapest right sum is too much. No later left sum can do better, so we stop.

### Why nothing is missed

Each cell of the grid is settled once. It is counted when its row is reached, or it is crossed out because its right sum was more than the room. A crossed-out right sum could never fit in a later row, because the room there is no bigger.

A total exactly on the budget counts. So `j` moves only when the right sum is **more** than the room, not when it is equal. For pants 2 and 3, shirt 4, shoes 1, skirt 5 and budget 13, the pants 3 way costs exactly 13. A strict comparison drops it and returns 1. The answer is 2.

The count can reach 8.1 billion, which is too large for a 32-bit integer. Use a 64-bit one in C++ and Java.

### Cost

Each side has up to n² sums, which is 90,000 here. Sorting them takes O(n² log n) time. The count after that is cheap: `left` is read once, and `j` only moves down, so it is O(n²) steps in total. The two lists of sums take O(n²) space.

You could also binary search `right` for each left sum. That takes O(n² log n) time too, so the total cost is the same.
