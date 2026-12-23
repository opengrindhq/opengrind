## Try every sale day

Without the cooldown, you would take every rise in price. With it, a sale today can cost you a better purchase tomorrow.

The picture below takes every rise anyway, on the third example. Watch the second rise: it buys on the day after a sale.

<figure data-figure="every-rise"></figure>

So some rises must be given up, and no single price tells us which. The simplest way to be sure is to try every trade.

Take one day, and say we own nothing that morning. We can skip the day, or buy that day and sell on some later day. After a sale on day `j`, day `j + 1` is the cooldown, so the next purchase can be on day `j + 2`. What can still be earned from there is the same question on a shorter list.

So work from the last day back, and write each day's answer in a box. The boxes a trade jumps to are then already filled. In the picture below, grey days are the sales tried, orange is the best one, and the arrow shows where the larger total came from.

<figure data-figure="every-sale"></figure>

Nothing is missed, because every purchase meets every later sale. The jump must be exactly two days. Waiting one more day fails on `[1, 5, 2, 3, 9]`: selling at 5 and buying at 3 is allowed, and it earns 10.

Each of the `n` days tries up to `n` sales, which is O(n²) time. The boxes take O(n) space. For 5,000 prices that is about 12 million sales tried. The next idea removes the search for a sale day.

## Three states per day

We don't need to know when a share will be sold. We only need to know what we can do tomorrow. That depends on where we stand tonight: **holding** a share, **sold** today, or at **rest**, free to buy.

The picture below shows the three places, then the moves of one day, then the move the cooldown forbids.

<figure data-figure="situations"></figure>

Two people in the same place tonight have the same choices from then on. So only the one with more money matters. For each place, keep one number: the best total so far. Buying subtracts the price and selling adds it, so a total can be below zero while we hold.

Each new day works out the three numbers from yesterday's three:

- **holding**: keep the share, or buy today from rest.
- **sold**: sell the share we were holding.
- **rest**: do nothing, or finish the cooldown after yesterday's sale.

The picture below fills one column a day, and lists every way into each place with the best in blue. Watch the step for day 2. Day 1's sold total is red. It is the largest of yesterday's three, but we can't buy from it.

<figure data-figure="day-by-day"></figure>

The answer is the larger of sold and rest on the last day. Holding is left out, because a share we never sell earns nothing. Rest covers the case where no trade makes money.

### Why nothing is missed

Every legal plan ends each day in one of the three places. Every legal move is one of the arrows, and we keep the best way into each place.

Merging sold into rest breaks this. On `[1, 5, 2, 9]` it would sell at 5, buy at 2 the next day, and report 11. The answer is 8. The order of the updates matters too: sold must read yesterday's holding, rest must read yesterday's sold, and a purchase must read yesterday's rest.

Following a few situations from step to step like this is called state machine dynamic programming.

### Cost

Each price takes constant work, so this is O(n) time. Only three totals are kept, so it is O(1) space.
