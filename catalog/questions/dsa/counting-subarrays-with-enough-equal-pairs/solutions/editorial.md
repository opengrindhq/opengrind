## Count the pairs in every subarray

One new number can make many pairs at once, or none. So it's hard to see where a good subarray begins. Checking them all is the place to start.

Fix the last position, `right`. Then move the start, `left`, back one place at a time. Keep a count of each value inside. A number that joins makes one new pair with every copy of it already there. A third 3, for example, makes two new pairs.

The picture below runs this on `[5, 8, 5, 3, 3, 3, 5]` with `k = 2`. The grid has a cell for every subarray: its row is the end, its column the start. Each step fills one row.

<figure data-figure="every-subarray"></figure>

No subarray is skipped, so the count is right. But `n` numbers have `n(n + 1)/2` subarrays, so this is O(n²) time. The counts can hold every value, so it is O(n) space. For 100,000 numbers that is about 5 billion checks, which is too slow.

The grid shows the waste. In each row, the green cells run from start 0 up to some last start. And from one row to the next, that last green cell never moves left.

## Shrink from the left while the window keeps enough pairs

For each end we only need one thing: the latest start that works. Every earlier start holds all of that subarray and more, so it has at least as many pairs. If the latest start is `left`, then `left + 1` starts work. We add them in one sum.

The insight: the latest start never moves back. A new number on the right takes no pair away, so a start that worked still works.

So keep a window, the subarray from `left` to `right`. Keep the count of each value inside it, and its number of equal pairs. For each new number:

1. Add one pair for each copy already inside, then count the number itself.
2. Work out `rest`, the pairs that would stay if the leftmost number left. That number loses one pair for each *other* copy of it, so its count minus one.
3. While `rest` is at least `k`, drop that number, move `left` right, and work out `rest` again.
4. If the window has at least `k` pairs, add `left + 1`.

Watch the purple cell in the picture below, the latest start. It only stays or moves right.

<figure data-figure="shrink-window"></figure>

The rows add 1, 4 and 4, which makes 9. At position 5 the third 3 makes two pairs at once. The 5, the 8 and the other 5 can then all leave. At position 6, the new 5 finds no other 5 in the window, so nothing changes.

This is the sliding window technique, with a hash map of counts.

### Why nothing is missed

Every subarray has one end, so it sits in exactly one row. Starts up to `left` keep at least `k` pairs. The loop stops when dropping one more number would leave fewer than `k`, and later starts hold no more than that. Before the window first reaches `k` pairs, `left` is still 0. Then even the longest subarray falls short, and the row adds nothing.

### Three traps

- **Dropping only one number for each end.** One arrival can make room for several drops. On `[1, 1, 2, 2]` with `k = 1`, an `if` in place of the loop gives 4, but the answer is 5.
- **Taking away the full count.** A number doesn't pair with itself. Subtracting the count instead of the count minus one gives 2 on `[7, 1, 7, 1, 7]` with `k = 2`, but the answer is 3.
- **Keeping the total in 32 bits.** With 100,000 equal numbers and `k = 1`, the answer is 4,999,950,000.

### Cost

Each number enters the window once and leaves at most once. Each move changes one entry of the hash map, which takes constant time on average. So the whole pass is O(n) time. The map can hold every different value, so it is O(n) space.
