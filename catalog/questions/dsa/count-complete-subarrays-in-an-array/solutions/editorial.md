## Check every stretch

One value can appear many times, so it's hard to see where a complete stretch may begin or end. Checking them all is the place to start.

First count the different values in the whole list. Call that number `need`. Then fix a start and move the end one place at a time, keeping a set of the values met so far. Each time the set holds `need` values, count one stretch.

The picture below runs this on `[20, 50, 20, 90, 20, 50, 50]`, where `need` is 3. The grid has a cell for every stretch: its row is the start, its column the end. Each step fills one row.

<figure data-figure="every-stretch"></figure>

No stretch is skipped, so the count is right. But a list of `n` numbers has `n(n + 1)/2` stretches, so this is O(n²) time. The set can hold every value, so it is O(n) space. For 1,000 numbers that is 500,500 checks, which still runs in time. For 100,000 numbers it would be 5 billion.

Two things in the grid show the waste. Once a row turns green, it stays green to its end. And the first green cell never moves left from one row to the next.

## Slide a window over the array

We only need one thing from each row: its first complete end. Call it `first`.

Adding a number to a stretch never takes a value away. So every end from `first` to the last position also works. In a list of `n` numbers that makes `n - first` stretches, added in one sum.

The insight: `first` never moves left. If a stretch was too short to be complete, cutting its start off can't complete it. So the next start can carry on from where the last one stopped.

Keep a window, the stretch from `start` up to the furthest number read. Keep a count of each value inside it. Then, for each start:

1. While a value is missing, take in the next number.
2. If the list runs out first, stop. A later start can't hold more.
3. Otherwise the window ends at `first`. Add `n - first`.
4. Take the number at the start out of the counts. When its count drops to zero, delete its entry.

The entries left in `counts` are the values in the window. So `len(counts)` says whether one is missing.

In the picture below, each step settles a whole row. Watch the purple cell, the first complete end: it only stays or moves right.

<figure data-figure="slide-window"></figure>

The rows add 4, 4, 2 and 2, which makes 12. When 50 leaves at start 1, no 50 is left inside. The window must read on to the next 50, at position 5. At start 4 the only 90 is gone, so nothing more can count.

This is the sliding window technique. In the code, `end` is the next position to read, so the window's last number is at `end - 1`.

### Why nothing is missed

Every stretch has one start, so it sits in exactly one row. In that row, the ends before `first` miss a value, and the ends from `first` on miss none. So each complete stretch is counted once, and no other is counted.

### Two traps

- **Counting one stretch for each start.** On `[3, 1, 2, 1, 3]` that gives 3, but the answer is 5. From the first 3, the stretch that ends at the 2 is complete, and so are both longer ones.
- **Leaving a value in the counts at zero.** The window then looks complete after the value has gone. On `[1, 2]` that gives 2, but only the whole list counts.

### Cost

Each number enters the window once and leaves at most once. Each move is one change to a hash map, which takes constant time on average. So the whole pass is O(n) time. The map can hold every different value, so it is O(n) space.
