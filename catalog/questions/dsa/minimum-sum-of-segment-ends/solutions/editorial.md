## Try every start for each piece

A piece can often stop in several places and still match its target. The cheapest stop may leave numbers that can't match the next one. So we can't settle the first piece before we know about the rest.

Trying every full cut is hopeless: even 20 numbers in 10 pieces can be cut in 92,378 ways. But most of those cuts repeat the same work. Suppose we know where a piece starts. How the numbers before it were cut makes no difference any more. Only their least total matters.

So place the pieces one at a time, and keep a list called `before`. `before[i]` is the least total for the first `i` numbers, using the pieces placed so far. If the next piece runs from `start` to `end` and its AND matches the target, the new total is `before[start] + nums[end]`. For each end, take the cheapest start that fits.

The picture below does this for `nums = [1, 5, 3, 7, 2, 6]` and `targets = [1, 2]`. Each step shades one end. The green starts match the target, and the smallest green amount wins.

<figure data-figure="every-start"></figure>

Building answers for longer beginnings of the list from shorter ones is called dynamic programming over prefixes.

It is correct, because every start and every end is tried for every piece. But 10,000 numbers have about 50 million pairs of start and end, and 10 targets go through them all 10 times. With `m` targets, that is O(m × n²) time. The lists take O(n) space.

## Group the piece starts by their AND value

Look down any column of that grid. The same AND appears again and again, because many starts end up equal.

An AND keeps a one only where both numbers have a one. So as a piece grows, its AND can lose ones but never gain any. Two starts with the same AND also stay equal, because every later number changes both in the same way.

In the picture below, starts with the same AND share a colour. Watch 2 arrive while the second piece is being placed: starts 2, 3 and 4 become equal.

<figure data-figure="same-and"></figure>

Equal starts differ only in what was paid before them, so only the cheapest can win. Keep one entry for each different AND, with the least amount paid. A hash map, a lookup from a key to a value, holds these entries with the AND as the key.

Each new number does three things:

- It is ANDed into every entry. Entries that become equal merge, and the cheapest stays.
- It may start a new piece, if the numbers before it have a total.
- It may end the piece, if there is an entry for the target. The total is that entry's amount plus this number.

The picture below runs this on the same list.

<figure data-figure="grouped"></figure>

### Why nothing is missed

A start is dropped only when another start has the same AND and paid no more. From then on, both match the same targets at the same ends. So the kept start always does at least as well.

It must be the cheapest one, not the first one found. On the list above, starts 2, 3 and 4 paid 5, 3 and 7. Keeping the first gives 5 + 6 = 11, but the answer is 9.

Closing each piece as soon as it matches fails too. On `nums = [2, 6, 1]` with `targets = [2, 1]`, it stops the first piece at 2. The rest then ANDs to 0, so it returns -1. Letting the first piece run to 6 gives 6 + 1 = 7.

### Cost

How many entries can there be? A number below 100,000 has at most 16 ones in binary. Walk the start to the left from any end, and each new AND has lost at least one of them. So there are at most 17 different ANDs.

Each number updates at most 17 entries, once for each target. That is O(m × n × log V) time, where `V` is the largest value: about 1.7 million updates at most. The lists of totals take O(n) space, and the entries add at most 17 more.
