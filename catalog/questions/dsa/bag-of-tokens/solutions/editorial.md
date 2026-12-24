## Sort, then spend from both ends

A point costs power, and power costs a point. The hard part is knowing which token to spend, which to sell, and when a sale is worth it.

The simplest way is to try everything. Each token can be spent, sold or left alone, so `n` tokens have 3^n plans, before we even choose an order. For 20 tokens that is about 3.5 billion. We need a rule for each move.

### Spend the cheapest

Every token spent gives the same one point. So spend the cheapest one, which leaves the most power for later.

The picture below uses only that rule, on the fourth example. Watch the blue band, which is the power in hand.

<figure data-figure="spend-only"></figure>

It stops at 2 points, and the answer is 3. We have points, but no way yet to turn one into power.

### Sell the most expensive

Every sale costs the same one point. So sell the token that gives back the most power: the most expensive one.

When is a sale worth it? Only when we are stuck, because a sale we don't need yet can wait. And then it is safe: **the token we sell is worth at least as much as the cheapest one**. Its power pays for the cheapest token on the next step, and the point comes back. Any power left over may buy more.

So sort the tokens, and keep one marker, `low`, on the cheapest unused token and another, `high`, on the most expensive. Each step makes one move:

1. If the power covers the cheapest token, spend it.
2. If not, and we have a point and at least two unused tokens, sell the most expensive.
3. Otherwise stop.

The picture below runs this on the same tokens. Watch the third step. The sale takes the points from 2 down to 1, and the power it brings pays for two more tokens.

<figure data-figure="spend-and-sell"></figure>

Two markers moving toward each other like this is called two pointers. Taking the best-looking move each time is called greedy.

### Why nothing is missed

Take any plan that spends some tokens and sells some others. Change it to spend the same number of the cheapest tokens and sell the same number of the most expensive. The points are the same, and there is never less power. So some best plan uses only the two ends.

Our steps follow such a plan and sell only when they must. So they reach each number of spent tokens with the fewest possible sales. Going on never hurts, because every sale wins its point back.

Three details break a near miss:

- **Selling the last token.** On `sell-the-last`, the 2 and the 3 are spent and only the 4 is left. Selling it drops the score from 2 to 1, with nothing left to buy. So we sell only while `low < high`, and we return the best score seen.
- **Selling with no points.** On `no-point-to-sell`, the power is 1 and the cheapest token costs 2. No move is allowed, so the answer is 0.
- **Stopping when the markers meet.** The last token can still be spent. On `single-token`, a loop that runs only while `low < high` returns 0, but the answer is 1.

### Cost

Sorting takes O(n log n) time. The walk after it takes O(n), because every step uses up one token or stops. The sorted copy takes O(n) space.
