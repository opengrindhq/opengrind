## Try each count from 1 upward

Nothing in the input tells you how many alloys a machine can make. But if you pick a count, you can work out what it costs.

Take machine `i` and a count. The count needs `count × composition[i][j]` units of metal `j`. Use the stock first, then buy what is missing. The picture below prices 3 alloys on machine 0 of the fourth example.

<figure data-figure="one-count"></figure>

Spare stock adds nothing to the cost. It can't be sold, so it never pays for another metal.

Now price 1 alloy, then 2, then 3, and stop at the first count that goes over the budget. Do this for each machine, and keep the best count. Green counts fit, and crossed-out counts cost too much.

<figure data-figure="count-each"></figure>

Stopping there is safe. One more alloy needs more of every metal, so the cost never goes down. Once a count is too dear, every larger count is too.

But the answer can be as large as 200 million. Trying every count up to it, with a pass over the metals for each, is O(k × n × answer) time. The space is O(1).

## Search the count for each machine

Look at one machine's costs across all the counts. Watch where the columns leave the orange band, which is the budget.

<figure data-figure="one-split"></figure>

The counts split once: the ones that fit, then the ones that cost too much. We want the last one that fits. We don't need to price every count to find it, because one price in the middle settles a whole side.

For each machine, keep two counts. `low` always fits, and `high` always costs too much.

- Start `low` at 0, because making nothing is free.
- Start `high` at `max(stock) + budget + 1`. Each alloy uses at least one unit of every metal. So that many alloys are at least `budget + 1` units short, and a unit costs at least one coin.

Then price the count halfway between them, `mid`. If it fits, move `low` to `mid`. If it costs too much, move `high` to `mid`. Stop when `low` and `high` are next to each other. Then `low` is the most this machine can make.

The picture below runs this on both machines. Watch the green cells and the crossed-out cells grow until they touch.

<figure data-figure="halve-counts"></figure>

Counting up priced 10 counts here, and this priced 6. The gap grows fast with larger numbers. Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

`low` only ever moves to a count that fits, and `high` only to one that doesn't. So the split between them is never lost. Each machine is searched alone, because only one may be used. The best of their counts is the answer.

### Two traps

Taking coins off for spare stock makes a count look too cheap. In `stock-covers-metal`, metal 1 has 100 units in stock and metal 0 has none. With 5 coins the answer is 5, but the version with a refund returns 52.

Starting `high` at the largest stock plus one forgets the units you can buy. In `rising-prices` the largest stock is 3, so that version stops at 3. The answer is 10.

In C++ and Java, work out the cost in 64 bits. A count near 200 million times 100 units is 20 billion.

### Cost

One price reads all `n` metals. A range of about 200 million counts is halved at most 28 times for each machine. That is O(k × n × log(max(stock) + budget)) time. Only a few numbers are kept, so the space is O(1).
