## Try every plan of trades

With prices 1, 5, 2 and 8, selling at 5 looks good until the price reaches 8. With a limit on trades, taking one now may cost you a better one later.

The simplest way to be sure is to try every plan. Pick a day to buy and a later day to sell at a higher price. Then plan the rest from the day after the sale, with one trade fewer.

The picture below does this for `prices = [1, 5, 2, 8]` and `k = 2`. Each line down is one trade, and each box holds the profit so far.

<figure data-figure="every-plan"></figure>

It is correct, because no plan that could win is left out. But each trade can choose from about n² pairs of days, and there are up to `k` trades. That is O(n^(2k)) time in the worst case. The space is O(k), for the trades of the plan being tried. With 1,000 days and 100 trades, it would never finish.

Look at the orange boxes at the end. Those three plans have the same days left and the same trades left. From then on they have the same choices, so only the richest could ever win. The other two were wasted work.

## Track the best cash for each number of trades

So what must we remember about a plan at the end of a day? Only two things: how many trades it has finished, and whether it holds a share. Those two facts are the place where the plan stands. The picture below lines up the places for `k = 2`.

<figure data-figure="places"></figure>

Two plans in the same place face the same future, so keep only the one with more money. That leaves one number for each place:

- `buy[j]`: the best total while holding a share, after at most `j` buys. It can be below zero, because the share is paid for but not sold.
- `sell[j]`: the best total while holding nothing, after at most `j` trades.

Each day offers two choices for each `j`:

- For `buy[j]`, keep the share, or buy today with what `j - 1` trades had made: `sell[j-1] - price`.
- For `sell[j]`, do nothing, or sell today: `buy[j] + price`.

The picture below runs this on the second example. Each step fills two boxes. Watch day 3 with the limit at 2: the profit of the first trade pays for the second share.

<figure data-figure="day-by-day"></figure>

The answer is `sell[k]` on the last day. A share still held is left out, because it was paid for and never sold.

### Why nothing is missed

Every plan stands in one of these places each night, and every legal move is one of the choices above. We drop a plan only when another in the same place has at least as much money.

"At most" matters too. When a second trade can't help, `sell[2]` still holds the best single trade, so the last box is always the answer.

Three near misses break it:

- **Buying from `sell[j]` in place of `sell[j-1]`.** The limit is never used up. On `[1, 5, 2, 8]` with `k = 1` it returns 10, but the answer is 7.
- **Starting `buy` at 0.** The first share is then free. On `[7]` it returns 7, but the answer is 0. Start at minus infinity, which means "impossible".
- **Adding up the `k` biggest daily rises.** On `[2, 5, 1, 3, 6]` with `k = 2` that gives 6. Holding from 1 to 6 is one trade, not two, so the answer is 8.

Following a few places from day to day like this is called state machine dynamic programming.

### Cost

Each day updates `k` pairs of boxes, so this is O(n × k) time. For 1,000 days and 100 trades, that is 100,000 updates. Only the latest totals are kept, so it is O(k) space.
