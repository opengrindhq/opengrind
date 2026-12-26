## Rescan each window

Counting the distinct values of one window is easy. The trouble is how many windows there are, and how much they overlap.

The simplest method takes each window on its own. Read its `k` values and keep one copy of each. Before keeping a value, check it against the ones already kept. The number kept is the answer for that window.

The picture below does this for the first example, with `k = 4`. Each row of the grid is one window. Watch how much of it turns orange: those values were read for an earlier window.

<figure data-figure="every-window"></figure>

This is correct, because every window is read in full. But a window costs up to `k` checks for each of its `k` values, and there are `n - k + 1` windows. That is O(n k²) time, and O(k) space for the kept copies. With 10,000 distinct values and `k = 2,500`, it makes about 23 billion checks.

Keeping the copies in a hash set makes each check quick, for O(n k) time. It still reads all the orange values again.

## Carry the counts to the next window

Two neighbouring windows share all but two values. When the window moves one place, one value leaves and one joins. So count the first window once, then change only what those two values change.

What should we keep? A hash map with one entry for each value in the window. The entry says how many copies are inside. The number of entries is then the number of distinct values.

In the first example, the first window is 1, 2, 1, 3. The entry for 1 says two copies, and 2 and 3 have one each. That is three entries for three distinct values.

Now the window moves, and each of the two values has a rule:

- **The value that leaves:** its count goes down by one. If it reaches 0, the last copy has left, so its entry is removed.
- **The value that joins:** its count goes up by one. If it had no entry, it gets one.

The picture below starts from the counted first window. Watch which entries stay, go or are added.

<figure data-figure="next-windows"></figure>

This method is called a sliding window, here one of fixed size.

### Why nothing is missed

The counts are right for the first window. Each move makes the only two changes the window goes through, so they are right for the next one too. An entry exists exactly while a copy is inside, so counting entries counts distinct values. Every window is reached, one move at a time.

When `k = n`, there is one window and it never moves. When `k = 1`, every answer is 1.

### Two ways it goes wrong

**The entry stays at 0.** A value that has left is still counted. On the first example this shows only in the last window. The array `[1, 2, 3]` with `k = 2` shows it at once: the code gives 3 for a window of two values.

<figure data-figure="stale-entry"></figure>

**Every value that leaves takes one off.** But another copy may still be inside, and then nothing should change. The shortest case is `[1, 1, 2]` with `k = 2`: the code gives 1 for the window 1, 2.

<figure data-figure="always-minus"></figure>

A hash set in place of the counts fails on that same array. It can't tell that a second 1 is still inside.

### Cost

Each value joins once and leaves at most once. Each change to the hash map takes constant time on average. That is O(n) time, whatever `k` is. The map holds at most `k` entries, so the space is O(k).
