## Use it or skip it, recursively

Counting ways to pay is easy to get almost right. The hard part is counting 1 + 2 and 2 + 1 as one way, not two.

So settle the coins in a fixed order, and make one small choice at a time. Look at the current coin. Either skip it for good and move to the next coin, or use it once and stay on it. Staying is what lets a coin be used again.

When nothing is left to pay, we have finished one combination. When the coins run out first, that path gives none.

The picture below pays 3 with coins 1 and 2. Follow the lines down to a green circle and you can read off a combination.

<figure data-figure="choices"></figure>

A skipped coin never comes back. So all the 1s are chosen before any 2, and 2 + 1 is never built after 1 + 2. That is why each combination gets exactly one green circle.

The trouble is the size of the tree. Each box can split in two, and a path can be `n + amount` choices long for `n` coins. That is O(2^(n + amount)) time in the worst case, and O(n + amount) space for the calls.

## The same recursion with a memo

Two boxes in that tree asked the same question: how many ways can 1 be paid with only the 2s? The answer depends on two things, the coins still allowed and the amount left. How we got there doesn't matter.

So keep a box for each pair, and fill it the first time. When the pair comes up again, read the box. This is memoization.

<figure data-figure="memo"></figure>

In the picture, the orange box in the tree has nothing under it. Its answer came from the grid. Here that saves only one call, but on large amounts it saves almost all of them.

The amount alone is not enough as a key. Paying 2 has two ways with coins 1 and 2, but only one way with the 2s alone.

There are `n × (amount + 1)` pairs at most, and each does constant work. That is O(n · amount) time and space. With a coin of 1 the calls go about `amount` deep, which can overflow the stack in some languages.

## Bottom-up table over coins and amounts

We can fill the same grid without recursion. A box needs only two others: the one below it, for skipping the coin, and one to its left in the same row, for using it. So start at the last coin's row, and go left to right.

<figure data-figure="rows"></figure>

Watch which row the arrow starts from. It stays in the same row, because the coin is still allowed. Reading the row below there would let each coin be used only once.

Column 0 is all ones, because no coins is one way to pay nothing. Start it at 0 and every count stays 0.

There are `n × amount` boxes to fill, each with one addition. That is O(n · amount) time and space.

## One row, coins in the outer loop

A row needs only itself and the row below. So keep one row and update it in place. Before a box is changed, it still holds the count without this coin. We add the count from one coin back.

Which coin goes first doesn't change the count, so take them in the order given.

<figure data-figure="one-row"></figure>

Go left to right. The box one coin back has then already counted this coin, so it can be used again. Going right to left would use each coin at most once. With one coin of 3 and amount 6, that returns 0, but 3 + 3 is a way.

Keep the coins in the outer loop. Each coin finishes all the boxes before the next one starts, so a combination is built in only one order. The next picture swaps the loops, on the same coins and amount.

<figure data-figure="orders"></figure>

Now every box tries every coin as the last one. It returns 3, but the answer is 2: it counted 1 + 2 and 2 + 1 as two ways.

This way of counting has a name, the unbounded knapsack: any number of copies, one total to reach. It takes O(n · amount) time and only O(amount) space.
