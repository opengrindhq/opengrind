## Check every window

The window with the largest sum may not qualify. In the fourth example, 7, 7, 7 sums to 21, but it holds only one value and we need two. So each window needs two facts: its sum, and how many different values it holds.

The simplest way is to take each window on its own. Read its `k` values, add them up, and keep one copy of each in a set. If the set holds at least `m` values, compare the sum with the best so far.

The picture below does this for the fourth example, with `k = 3` and `m = 2`. Each row of the grid is one window. Watch how much of it turns orange: those values were already read for an earlier window.

<figure data-figure="every-window"></figure>

This is correct, because every window is read in full. But there are `n - k + 1` windows of `k` values each. That is O(n × k) time, and O(k) space for the set. With 20,000 values and `k = 10,000`, it reads about 100 million values.

## Slide the window, keeping counts

Two neighboring windows share all but two values. When the window moves one place, one value joins and one leaves. So we can carry both facts along and change them only for those two values.

**The sum** is easy. Add the value that joins and subtract the one that leaves.

**The number of different values** needs more care. When a 7 leaves, another 7 may still be inside. So keep a hash map with one entry for each value in the window, holding how many copies are inside:

- **The value that joins:** its count goes up by one. If it had no entry, it gets one.
- **The value that leaves:** its count goes down by one. If it reaches 0, the last copy has left, so its entry is removed.

The number of entries is then the number of different values.

The picture below runs this on the same example. The first two steps only fill the first window. After that, watch the counts: see when an entry goes and when it stays.

<figure data-figure="next-windows"></figure>

The window 7, 7, 7 has the largest sum, but its one entry rules it out. The answer is 16. This method is called a sliding window, here one of fixed size.

### Why nothing is missed

Each move makes the only two changes the window goes through. So the sum and the counts stay right from one window to the next. Every window is checked once, when its last value joins.

Starting the best sum at 0 is safe, because every value is at least 1. Any window that qualifies beats 0. If none does, 0 is the answer asked for.

### Three ways it goes wrong

**An entry stays at 0.** A value that has left is still counted, so a window with too few different values can pass. The picture below makes this mistake on the same example, and the code returns 21.

<figure data-figure="stale-entry"></figure>

**An entry goes too early.** If one copy leaving removes the entry, the other copies are forgotten. On the same example, the last window then seems to hold only the 2, and the code returns 15. A set in place of the counts fails the same way.

**The sum overflows.** With 20,000 values near 10⁹, a window can sum to about 2 × 10¹³. That doesn't fit in 32 bits, so C++ and Java need a 64-bit sum.

### Cost

Each value joins once and leaves at most once. Each change to the hash map takes constant time on average, so the time is O(n), whatever `k` is. The map never holds more than `k + 1` entries, so the space is O(k).
