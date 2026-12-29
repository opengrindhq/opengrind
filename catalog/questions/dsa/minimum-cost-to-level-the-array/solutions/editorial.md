## Pair as far as the biggest need allows

Two things are unknown: the level where all the values should meet, and how many paired moves fit once we pick it. The level need not be the largest value. Going higher can create cheap pairs that were not possible before.

Trying every level works, if we can price one. But for three values near a million, the cost can keep falling for another million levels. We need to price a level quickly, and then find the few levels worth pricing.

### Price one level

Fix a level. The number of raises is now fixed too: `n × level - total`. Two single moves cost `2 × cost1`. When a pair is cheaper than that, we want as many pairs as possible.

A pair needs two different values, and that is the limit. Split the raises into those of the lowest value, which needs the most, and those of all the others.

The picture below prices the levels of the fourth example. Watch the red cells: each is a raise with no partner.

<figure data-figure="line-up"></figure>

There are two cases:

- **The lowest value needs more than the others together.** Every raise of the others gets a partner. The rest of the lowest value's raises are singles.
- **It doesn't.** Then all the raises pair up, except one when their number is odd.

The second case always works. Write the raises in a line, grouped by value, and cut the line in half. Put the second half under the first. No value has more than half the raises, so no column holds the same value twice.

Both cases fit in one line: `pairs = min(need // 2, rest)`, where `rest` is what the others need together.

Dropping `rest` is the common mistake. The picture below runs it on the values 1 and 5.

<figure data-figure="self-pairs"></figure>

### Find the levels worth pricing

Now raise the level by one and see what changes. The lowest value needs one more raise, and the others need `n - 1` more. If it still needs at least as much as they do after the step, each of their new raises finds a partner. So there are `n - 1` more pairs and `n - 2` fewer singles. The cost changes by the same amount at each such step, so it moves in a straight line.

<figure data-figure="level-costs"></figure>

A straight line is lowest at one of its ends. So on that stretch we price only the two ends. The first is the largest value.

The line can also rise. With prices of 5 and 3 on the same values, each level up costs 1 more, and staying at 4 is best.

Now find the other end. The others have caught up at the first level where `(n - 2) × level` reaches `total - 2 × low`. The code calls this level `boundary`, and never lets it fall below the largest value. If the two sides are equal at `boundary`, the line ends there. If the others have gone past, it ends one level before. The code prices both.

From there on, at most one single is left. Two levels up means `n` more pairs and saves nothing. So only `boundary` and the level after it can win.

That leaves four levels: the largest value, `boundary` and its two neighbours. The code prices a few more next to them, which does no harm.

Two inputs need no special care. With two values, the others never catch up, and each level up only adds a pair. When pairs cost too much, each level up only adds singles. Either way the largest value wins, and it is on the list.

### Cost

One pass finds the lowest value, the largest and the total. The levels to price are at most seven, so this is O(n) time and O(1) space.

A cost can reach about 10^17, so C++ and Java need 64-bit integers, and JavaScript needs `BigInt` for the final product. Take the modulo only at the end. After it, a larger cost can look smaller.
