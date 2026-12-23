## Sorted rows, taking the largest first

The largest sum is easy: add the two largest numbers. The second largest is harder, because it could drop to a smaller number in either array.

The simplest way is to work out every sum, sort them all, and keep the first `k`. That is always correct. But two arrays of 100,000 numbers make 10 billion sums, and we return at most 100,000 of them.

### A shortcut that misses sums

It's tempting to sort both arrays and add the numbers of equal rank: largest with largest, second with second. The picture below tries it on `a = [1, 10]` and `b = [2, 3]`, with `k = 2`. The answer is `[13, 12]`.

<figure data-figure="by-rank"></figure>

The 10 belongs in both of the best sums. So a number must stay in play after it's used.

### One waiting sum for each row

Put every sum in a grid, with `a` down the side and `b` across the top, both sorted smallest first. Each row is one number of `a` added to every number of `b`.

Going left along a row, `b` gets smaller, so the sums never rise. **The best sum left in a row is therefore the last one not yet taken.** We need to know only that one sum for each row.

So start with the last cell of every row. Take the largest of them, then work out the cell to its left, which becomes that row's best. Do this `k` times.

We need the largest of many waiting sums, again and again. A max-heap does that: it hands back its largest item quickly and lets us add new ones.

The picture below runs this on the fourth example. Watch how much of the grid stays blank, and what happens when two sums tie.

<figure data-figure="rows"></figure>

### Why nothing is missed

Every sum not yet taken is in some row. It is that row's waiting sum, or it is to the left of it and no larger. So the largest waiting sum is the largest of all the sums left.

The last cell of a row enters the heap at the start. Every other cell enters once, when the cell to its right is taken. So equal sums from different pairs each get a place, and no pair counts twice. Pushing the neighbour above as well would add some pairs twice.

Here are the arrays that broke the shortcut. One row gives both sums, and then it has nothing left.

<figure data-figure="row-ends"></figure>

A row that has reached its first cell adds nothing more. Without that check, the code would step past the start of `b`.

### Cost

Call the length of each array `N`. Sorting takes O(N log N). Building the heap from `N` sums takes no more than that. Each of the `k` steps takes one sum out and puts at most one in, which is O(log N).

The total is O(N log N + k log N) time. The heap never holds more than one sum for each row, so the space is O(N).

Only `b` has to be sorted for this to work, since the argument is about one row at a time. Sorting `a` as well keeps the grid easy to read and doesn't change the cost.
