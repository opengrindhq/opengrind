## Rescan every shift count for every kind

A cheap chocolate can stand in for dearer kinds, but only after we pay to shift it there. How many shifts are worth paying for? We can't tell in advance, so try each number.

Say we stop after `k` shifts. We may buy at any moment until then. So each kind has had `k + 1` prices: one before any shift, and one after each shift. Take the lowest price for each kind, add them up, then add `k × x`.

The picture below does this on the third example. Each row of the top grid holds the prices after one more shift. Watch how many rows turn grey at each step.

<figure data-figure="reread"></figure>

We never need `n` shifts or more. After `n` shifts every chocolate is back at its first kind, so no kind gets a new price.

It is correct, because each number of shifts gets its own best total. But `k` shifts mean reading `k + 1` prices for every kind, and most of them were read the step before. That is O(n³) time. With 1,000 chocolates it reads about 500 million prices. It keeps one price per kind, so O(n) space.

## Keep the cheapest price for each kind as shifts go by

One more shift gives each kind just one new price. All its older prices are already summed up by one number: the lowest of them.

So keep that lowest price for each kind. At each shift, compare it with the one new price and keep the smaller. This is called a running minimum.

The picture below runs it on the same five chocolates. Each step reads a single row of prices. Blue prices replace the ones kept; the rest are copied down.

<figure data-figure="carry"></figure>

The total falls from 23 to 12 to 11, then climbs to 12 and 13. Early shifts save a lot. Later ones save less than the 2 they cost.

### Why it is correct

The lowest of `k + 1` prices is the smaller of two things: the lowest of the first `k`, and the newest one. So the kept prices are exactly what the rescan would find. The shift cost is the same whatever we buy, so each kind can take its own lowest price.

A tempting shortcut looks at only two prices for each kind: its first and its newest. On prices `[100, 1, 100]` with `x = 1`, that returns 103. The right answer is 5: buy the 1 before shifting, after one shift and after two. The shortcut forgets the price from the shift in the middle.

Another shortcut buys only the very cheapest chocolate, `n` times. On the third example that costs 5 + 8 = 13, and two shifts do better with 11.

### Cost

Each of the `n` shift counts does one comparison and one addition per kind. That is O(n²) time, about a million comparisons for 1,000 chocolates. We store two lists with one price per kind, the lowest and the newest, so O(n) space.

Prices reach 10⁹ and there can be 1,000 of them, so the total can reach 10¹². In Java and C++, use a 64-bit integer for the sum and for `k × x`.
