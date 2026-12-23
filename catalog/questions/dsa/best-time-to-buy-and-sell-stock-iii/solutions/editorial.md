## Try every split

One trade is easy: remember the cheapest price so far, and ask what selling today would earn. With two trades, the best single trade may not be part of the best plan. On the fourth example, the best single trade buys at 2 and sells at 12, for 10. Selling at 8 on the way and buying back at 3 makes 15.

Two trades that don't overlap fit on either side of some day. The first has sold by that day, and the second buys on that day or later. Call it the split. Once it is fixed, the two sides don't affect each other, so take the best single trade on each side and add them.

We don't know the right split, so try them all. In the picture below, watch the total when the split first lands between two rises.

<figure data-figure="every-split"></figure>

No pair of trades is missed, because every pair has a split. If one trade is enough, the other side earns 0.

Each of the `n` splits scans the whole list again. That is O(n²) time and O(1) extra space. For 100,000 days it is 10 billion steps, which is too slow. Moving the split by one day changes very little, yet we start from scratch each time.

## Track four values

We don't need to know when the first trade was sold. We only need to know how much cash it left us.

Every plan moves through the same four stages in the same order: first buy, first sale, second buy, second sale. It may stop early. Cash starts at 0. A buy takes the price away, so cash can be negative while we own a share.

<figure data-figure="stages"></figure>

Two plans in the same stage have the same moves ahead of them. So keep only the one with more cash. That leaves four numbers: `buy1`, `sell1`, `buy2` and `sell2`.

Each day, a stage has two choices. It keeps its cash, or it takes a move from the stage before it at today's price. The picture below fills one day at a time. Watch day 3, where the 6 from the first trade helps pay for the second buy.

<figure data-figure="day-by-day"></figure>

The answer is `sell2`. It also covers plans with fewer trades, because a trade that buys and sells on the same day earns 0.

Keeping the best value for each stage and moving between stages day by day is called state machine dynamic programming.

### Why nothing is missed

On any day, a plan waits or makes a move, and each stage keeps the better of the two. So each number is the best over every plan that has reached that stage.

The four updates run in order, so a stage reads what the one before it worked out today. That is safe. It allows a buy and a sale on the same day, which the question allows too.

The trap is the starting value. If the buys started at 0, a share would cost nothing. On `[9, 8, 7, 6, 5, 4, 3]` that mistake reports a profit, but the answer is 0. So the buys start at minus infinity, or a very low number. The picture below shows a falling list done right.

<figure data-figure="only-falls"></figure>

### Cost

Each price takes four small updates, so this is O(n) time. Only four numbers are kept, so it is O(1) space.
