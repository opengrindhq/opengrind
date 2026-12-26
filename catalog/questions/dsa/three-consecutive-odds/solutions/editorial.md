## Try every triple

Finding odd numbers is easy. But three of them count only when they sit side by side, and we don't know where such a group starts.

The simplest way is to try every set of three positions `i < j < k`. Accept a set when its boxes are side by side and all three numbers are odd.

The picture below does this on `[7, 4, 9, 1, 3]`. The grid has a row for each set of three. Watch for the rows whose numbers are all odd but whose boxes are apart.

<figure data-figure="every-triple"></figure>

It is correct, because no set is skipped. But most of the work is wasted: seven of the ten sets were never side by side. For 1,000 numbers there are about 166 million sets, and only 998 of them are side by side. The time is O(n³) and the space is O(1).

## Keep a running count

Only sets that sit side by side matter, and there is one for each start. We don't even have to check those one by one.

Read the list from left to right and remember one thing: how many odd numbers in a row end at the box just read. Call it `run`. An odd number adds one to it. An even number sets it back to 0, because no group of three can include that number or reach across it.

When `run` reaches 3, the last three numbers are all odd, so return `true`. If the list ends first, return `false`. Reading a list once like this is called a single pass, or a linear scan.

The picture below reads the same list. Its grid keeps only the three sets that sit side by side. Watch the 4: it rules out two of them at once.

<figure data-figure="one-count"></figure>

### Why nothing is missed

Take the first place where three odd numbers sit in a row. Nothing even comes between them, so `run` goes up at each one. It must reach 3 by the third.

It also never says `true` by mistake. `run` is 3 only when the last three numbers read were all odd.

### The traps

**Counting every odd number.** The next list has five odd numbers, but no three in a row. A count that never goes back to 0 would return `true`. Watch `run` stop at 2 twice.

<figure data-figure="never-three"></figure>

**Stepping two places at a time.** On `[2, 1, 3, 5]` the group starts at position 1. A loop that checks only starts 0, 2, 4 and so on never looks there, and returns `false`.

**Giving up at the first even number.** An even number ends one run, not the search. In `[7, 4, 9, 1, 3]` the answer comes after the 4.

### Cost

Each number is read at most once, with constant work, so the time is O(n). Only `run` is kept, so the space is O(1).
