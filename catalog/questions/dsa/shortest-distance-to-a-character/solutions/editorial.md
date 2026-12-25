## Scan every occurrence

Every position has a nearest copy of `c`, but it may be behind you or ahead of you.

The plain way is to check them all. First collect the positions where `c` occurs. Then, for each index, measure the distance to every copy and keep the smallest.

The picture below does this on the first example, where `o` sits at positions 1 and 5. Each step fills one column.

<figure data-figure="every-copy"></figure>

It is correct, because no copy is skipped. The cost is one measurement for every pair of an index and a copy. With `k` copies that is O(n·k) time, and O(k) space for their positions.

When `c` is rare, this is fast. When half of 10,000 letters are `c`, it takes about 50 million measurements. Most of them are to copies that are clearly too far away.

## Two passes

Look at the copies on one side only, say the left. Of those, the nearest is always the last one you passed. So a walk from left to right needs to remember just one position.

When a new copy comes, it takes the old one's place. Every index still to come is closer to the new copy, so the old one can never be nearest again.

Watch the bracket in the picture below: it is the distance back to the remembered copy. Then look at the two red distances at the end.

<figure data-figure="left-walk"></figure>

The left walk misses copies on the right. So walk again, from right to left, with a fresh memory. This time the remembered copy is the nearest one on the right.

Each index already holds its distance to the left. Keep the smaller of the two.

<figure data-figure="right-walk"></figure>

### Why it is correct

The nearest copy is at the index itself, on its left or on its right. The first walk measures the nearest one at or before each index. The second measures the nearest one at or after it. No other copy can be closer, so the smaller distance is the answer.

### Before the first copy

Some indices have no copy on their left. They need a starting value that never wins, so each distance starts at `n`, the length of the string. The largest real distance is `n - 1`. Since `c` occurs at least once, one of the two walks always replaces that `n`.

A tempting shortcut is to start the remembered position at 0. That invents a copy at the start of the string. On `s = "abcdef"` with `c = "f"`, index 0 would get 0 instead of 5.

### Cost

Each walk does constant work per index, so this is O(n) time, however common `c` is. The list of distances takes O(n) space, and it is the output. Beyond it we store only the remembered position, which is O(1).
