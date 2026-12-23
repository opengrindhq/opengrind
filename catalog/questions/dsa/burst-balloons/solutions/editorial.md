## Try every burst order

What a balloon pays depends on who is beside it, and every burst changes that. So the order matters, and no first burst is sure to be right.

The simplest way is to try them all. Burst one balloon and collect its coins. The row that is left is the same question with one balloon fewer. Add the two, and keep the best total over every first burst.

The picture below does this for the two balloons of the second example. Each line is one burst with its coins. Watch the last step: both first bursts pay 21, but they leave different rows.

<figure data-figure="every-order"></figure>

That is also why bursting whatever pays most now can fail. In `[1, 0, 2, 6]` the 0 pays nothing, yet it should go first. It lets the 2 stand between the 1 and the 6, and the total is 24. Taking the biggest payout first, the 6 for 12 coins, ends with less.

Trying everything is correct, because no order is skipped. But `n` balloons have `n!` orders. Ten balloons already have over 3 million. That is O(n!) time, and O(n²) space for the shorter rows held at once.

## Choose the last balloon in each stretch

We want to split the row into smaller questions. The first burst is a bad place to split, because its two sides become neighbours. The last burst is a good one: that balloon keeps its two sides apart until both are gone.

The picture below shows both choices on the fourth example, `[2, 5, 3]`. A 1 is added at each end, so every balloon has something on both sides.

<figure data-figure="first-or-last"></figure>

Now take any two walls, with some balloons between them. A wall is a balloon, or an end 1, that stays up while everything between is burst. Call what is between them a stretch. Some balloon in it bursts last, and then only the walls are beside it. So it pays `left wall × its number × right wall`.

Before that, each of its sides is a shorter stretch. The last balloon is one of its walls. So the best total with this balloon last is three numbers added: the best of its left side, the best of its right side, and its own burst. We try each balloon as the last one and keep the largest.

Longer stretches need only shorter ones, so fill a table from short to long. The picture below does it for the fourth example. Watch the blue and orange cells: they are the two sides, always filled before they are read. The top right cell is the whole row, and it holds the answer.

<figure data-figure="stretches"></figure>

Filling a table of stretches from short to long is called interval dynamic programming.

### Why it is correct

Every order has some last balloon in each stretch, and we try each one. The two sides can't affect each other, because the last balloon hangs between them the whole time. So the best of each side can simply be added.

The neighbours must be the walls, not the balloons next to it in `nums`. For `[2, 7, 4]`, using the neighbours from `nums` gives 98. It lets both the 2 and the 4 multiply by the 7, as if the 7 still hung there after its own big burst. The answer is 68.

### Cost

There are about `n²/2` stretches, and each tries at most `n` last balloons. That is O(n³) time, about 4.5 million tries for 300 balloons. The table takes O(n²) space.

The code keeps a second copy of the table with rows and columns swapped. It holds nothing new. It lets the right side be read along a row, which is quicker than reading down a column.
