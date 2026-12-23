## Table of the two states for every day

Selling early pays a fee, and waiting risks a fall. On the day itself, you can't tell which mistake you are making.

Without a fee, you could take every rise. The picture below tries that rule with a fee, on prices `3, 7, 6, 9, 4, 8`. Watch what the small dip on day 2 costs it.

<figure data-figure="every-rise"></figure>

The rule makes 5, but 6 is possible. Holding through a dip is right when the dip costs less than another fee. So no rule about one day and the next is enough.

We could try every plan instead. On each day a plan can act or wait, so every extra day doubles the number of plans. With 50,000 days, that never finishes.

Most of those plans don't matter. At the end of a day you are in one of two states: you have no share, or you have one. Take two plans that end the day in the same state. From tomorrow on, they have exactly the same choices. So the richer plan stays ahead, and the other can be dropped.

That leaves two totals for each day. We call them **cash**, the best total with no share, and **holding**, the best total with one share. Holding starts below zero, because the share has been paid for and not yet sold.

Each new total has only two ways to come about:

- **Cash:** wait with no share, or sell today. Selling gives yesterday's holding, plus the price, minus the fee.
- **Holding:** keep the share, or buy today. Buying gives yesterday's cash, minus the price.

The picture below fills one box in each row for every day. Watch the kept share. Day 1 records a sale, but day 3 builds on the share that was never sold.

<figure data-figure="fill"></figure>

Moving between a few named situations like this is called a state machine. Filling the best total for each one, day by day, is dynamic programming.

### Why it is correct

Every plan is in one of the two states each evening. Every way to reach that state is weighed, starting from totals that are already the best. So the last day's cash is the best of all plans. A share still held at the end was paid for and never sold, so it can't beat cash.

The fee belongs in one place only. Charge it at the buy as well, and `prices = [1, 5]` with `fee = 1` gives 2, not 3.

### Cost

Each day does the same small amount of work, so this is O(n) time. The two rows hold a number for each day, so it is O(n) space.

## Two running totals

Each day reads only the boxes of the day before. Everything older can be forgotten, so the two rows shrink to two numbers.

The picture below makes the same walk with one pair of totals. Under the prices are the two states and the four moves between them. Watch which two moves win each day.

<figure data-figure="totals"></figure>

Work out `sell` and `buy` first, both from yesterday's totals, then update. That way each day makes one move from one clear pair.

Start holding at minus the first price, not at zero. Zero would mean the first share was free. On `prices = [5, 4, 3, 2, 1]` with `fee = 1`, that mistake sells it at once and returns 3, but the answer is 0.

### Cost

There is one pass over the prices, so this is O(n) time. Only a few numbers are stored, so it is O(1) extra space. Our Python code also copies the list when it slices off the first price. Loop over positions if that copy matters.
