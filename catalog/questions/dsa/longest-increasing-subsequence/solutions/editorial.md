## Try every subsequence

A rising run may skip values, so nothing on the list says which values belong to it.

The plain way is to try every choice. Each value is kept or dropped, so `n` values give 2^n choices. Check that the kept values rise strictly, and keep the longest choice that does.

This is correct, since every rising subsequence is one of the choices. But each value doubles the count, and the list can hold 2,500. Each check takes up to `n` steps, so the time is O(2^n · n). The space is O(n), for the choice being checked.

## Best run ending at each value

Every rising run ends at some value. So ask, for each position: what is the longest rising run that ends exactly here? Call it `best[i]`.

A value alone is a run of 1. A longer run ending at `nums[i]` has a value just before it, earlier and strictly smaller, and any run ending there can take `nums[i]` on. So `best[i]` is one more than the largest `best[j]` over the earlier `j` with `nums[j] < nums[i]`, or 1 when there is none. The answer is the largest `best`.

The picture below fills `best` for the first example. Watch the green cells: they sit under the earlier values small enough to come before the purple one. The second 4 finds none, since the first 4 is equal, not smaller.

<figure data-figure="ending-here"></figure>

Each value looks at every value before it, about n²/2 pairs, so the time is O(n²). The space is O(n), for `best`.

## Smallest value that ends each run length

A new value only asks the past: how long a run ends below me? Of two runs of one length, the one with the smaller last value lets more later values join. So for each length, only the smallest end matters.

Keep a list `ends`: for each length, the smallest value that can end a rising run that long. The entries rise, since a run one longer holds a shorter run that ends lower.

For each new value `x`, find the first end not smaller than `x`. The end before it is smaller, so `x` extends that shorter run by one: a run as long as the one at the found place, ending no higher. So write `x` there. If every end is smaller than `x`, it extends the longest run: append it. Since `ends` rises, a binary search finds the place.

The picture below places each value of the first example. Watch the purple end: each value lowers one end or adds a length. Grey marks the only ends the search compared.

<figure data-figure="ends"></figure>

After 3 replaces the first 4, `ends` holds 3 and 10, though 3 comes after 10. That is fine: each entry ends its own run, and only their number is the answer.

### Why it is right

The list grows only when `x` beats every end, and then a real run of the new length ends at `x`. So it is never too long. Nor too short: take any rising run. Ends only ever get lower, so the end kept for the run so far stays at or below its last value, and its next value always lands one length further.

### The traps

Taking each value that beats the last one kept fails on `[2, 5, 3, 4, 5, 6]`. The picture below runs it. Watch the crosses: once 5 is kept, 3 and 4 can't join.

<figure data-figure="greedy"></figure>

Skipping the 5 gives 2, 3, 4, 5, 6: five values. The kept ends never commit to one run, so they keep that room.

Comparing only neighbours finds 3 on `[1, 2, 0, 3, 4]`. A subsequence may skip the 0, so the answer is 4.

Letting equal values count as rising gives 9 on nine 4s, not 1. The search finds the first end not smaller than `x`, so an equal value replaces its twin.

### The cost

Each value does one binary search over at most `n` ends, so the time is O(n log n). The space is O(n), for `ends`.
