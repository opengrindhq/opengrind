## Pick each slot in turn

We want the smallest value first. But the smallest value may stand near the end, with too few values after it to reach `k`.

So fill the answer one place at a time. The first pick needs `k - 1` values after it, so hold back the last `k - 1` values. Take the smallest of the rest. If it appears twice, take the left copy, which leaves more values for later. Then do the same for the next place, starting just after that pick.

The picture below fills four places. The green value is the new pick, and the blue ones are the others this place could use. The brace marks what is held back.

<figure data-figure="slots"></figure>

This is correct, because an earlier place always counts more than a later one. But every place reads its whole range again. That is O(n·k) time. With 100,000 rising values and `k` of 50,000, it makes about 2.5 billion comparisons. The space is O(k) for the picks.

## Keep a stack of picks

The slow version reads the same values for place after place. Let's read each value once, and fix earlier picks as we go.

Say the last pick is 6 and we read 3. A list with 3 in that place beats every list with 6 there, whatever follows. **So a bigger pick should go when a smaller value arrives, as long as enough values remain to reach `k`.**

To know whether enough remain, count what we could still have without that pick: the picks under it, plus the values still to read, this one included. If that is at least `k`, drop it. Then ask the same about the pick now at the end. When we stop dropping, the new value joins if a place is free.

The picture below runs this on the same example. Watch the 1 arrive. It drops 8, but 4 must stay, because without it only three values could be had.

<figure data-figure="one-pass"></figure>

We add and drop only at the end, so the picks are a stack. This is called a monotonic stack: its values never go down, until too few values remain to drop a bigger one.

Two cases are left. An equal value does not push out the last pick. And a value that finds all `k` places taken is passed over.

<figure data-figure="places-full"></figure>

### Why it is correct

**Dropping a pick.** Everything under it stays the same, and its place gets a smaller value. The count says the list can still reach `k`. So every list that keeps the pick there loses.

**Keeping a bigger pick.** Without it, no list of `k` values can be finished. It has to stay, and so does everything under it.

**Passing a value over.** All `k` places are taken, and the last pick is no bigger than this value. Swapping them would gain nothing.

Leaving out the count is the usual slip. On `[1, 2, 3, 4, 0]` with `k = 2`, the 0 drops everything, and one value comes back instead of two.

<figure data-figure="no-count"></figure>

Two more slips are easy to make:

- **Dropping only one pick.** On `[5, 9, 9, 2, 8, 8, 1]` with `k = 3`, the 2 must drop both 9s and the 5. The answer is `[2, 8, 1]`.
- **Taking the later of two equal values.** On `[0, 3, 0, 1]` with `k = 2`, that skips the first 0 and returns `[0, 1]`. The answer is `[0, 0]`.

### Cost

One value may drop many picks, but each value joins at most once and is dropped at most once. So the whole read is O(n) time. The stack never holds more than `k` values, so the space is O(k).
