## Breadth-first search

A currency can have many rules, and the first one you try may lead the long way round. The first chain you find is not always the shortest.

The plain way is to follow every chain from the source and keep the shortest one that ends at the target. It is correct as long as no chain visits a currency twice. But each currency can branch into several others, so the number of chains explodes. Many of them pass through the same currency and repeat the same work after it.

### Reach everything near before anything far

Count outward from the source instead. First reach every currency one conversion away. From those, reach every currency two away, and so on.

When a currency turns up for the first time, everything with a smaller count has been reached already. So its first count is its fewest conversions, and it never needs another.

Two things make this work:

- A hash map from each currency to the currencies its rules give. It finds the rules out of a currency at once.
- A queue, a line where the first in is the first out. Each newly reached currency joins the back.

The picture below runs this on the fourth example. Each step reads one rule. Watch `SEK`: it is reached through `GBP` first, and the longer way through `CHF` arrives too late.

<figure data-figure="search"></figure>

Searching outward like this, nearest first, is called breadth-first search, or BFS.

### Why the first count is the fewest

Look at the counts in the line. They never go down from front to back, and they differ by one at most. A currency with count `d` only adds currencies with count `d + 1`, and those join behind everything already waiting.

So currencies leave the line in order of their counts. The first rule to reach a currency comes from the nearest currency that can. That is why we can stop the moment we reach the target.

Following one chain to its end first breaks this order. On the fourth example it goes through `EUR` and `CHF`, and returns 4 instead of 3.

If the line runs empty, every currency we can reach has a count and the target isn't one of them. The answer is -1. If the source is the target, return 0 before searching.

### Rules go one way

It is tempting to store each rule in both directions, as you would for a two-way road. The picture below does that on the second example, where no rule leads out of `JPY`.

<figure data-figure="both-ways"></figure>

It returns 2 for something that can't be done. Store each rule under its `from` currency only. Then `JPY` has nothing to read, the line is empty at once, and the answer is -1.

### Cost

Say there are `n` currencies and `m` rules. Building the map reads each rule once. Each currency joins the line at most once, so each rule is read at most once more. That is O(n + m) time.

The map, the counts and the line hold every rule and currency at most once, so the space is O(n + m).
