## Recount the flips over each entry

Walk from left to right, and keep a list of the starting positions of the flips chosen so far. For each entry, count how many of those flips cover it. If the entry is 0 after those flips, it needs a new flip starting here, and that flip is only legal if three entries remain. Otherwise the answer is -1.

This is correct, because each decision is forced in the same order. The work is the problem: each entry counts all earlier flips, so the time is O(n²) with O(n) space. At 100,000 entries, that is far too slow for the time limit.

## Flip at each zero

The first entry can only be changed by the flip that starts at index 0. So if it is 0, that flip must happen, and if it is 1, that flip must not. The same is true for the next entry: once the flips before it are fixed, only the flip starting at its index can still change it.

So scan from left to right. When the current entry is 0, flip it and the two after it. When the entry is 1, do nothing. Stop at the third-to-last entry, because a flip starting later would run past the end. At the end, every entry must be 1, or the answer is -1.

Take the array `[1, 0, 0, 1, 1, 1, 0]`, with `n = 7`:

| Index | Value now | Action | Array after |
|---|---|---|---|
| 0 | 1 | none | 1 0 0 1 1 1 0 |
| 1 | 0 | flip 1 to 3 | 1 1 1 0 1 1 0 |
| 2 | 1 | none | 1 1 1 0 1 1 0 |
| 3 | 0 | flip 3 to 5 | 1 1 1 1 0 0 0 |
| 4 | 0 | flip 4 to 6 | 1 1 1 1 1 1 1 |

Index 4 is the third-to-last entry, so its window still fits. The answer is 3.

Each entry is looked at once, and each flip changes three entries: O(n) time, O(n) space.
