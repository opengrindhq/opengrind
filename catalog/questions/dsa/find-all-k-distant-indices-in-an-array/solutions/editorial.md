## Check the neighbours of each index

An index counts because of a key somewhere near it, on either side. Several keys may be near it, and still it must be listed only once.

The simplest way is to let each index look around. Index `i` can reach the positions from `i - k` to `i + k`, cut off at the two ends of the list. Look through them from left to right. If one holds the key, `i` counts, and we stop looking.

The picture below runs this on the fourth example. Each step fills one row of the grid: blue cells are looks that missed, and the green one found the key.

<figure data-figure="every-neighbour"></figure>

It is correct, because it follows the rule word for word. Each index is added at most once, and the indices are visited in order, so the answer is already in order.

Watch the same positions being looked at again and again. Eight indices took 21 looks here. Each index may look at `2k + 1` positions, so this is O(n × k) time. Beyond the answer, it needs O(1) space.

## Sweep the indices with a pointer over the key positions

Most of those looks landed on positions that don't hold the key. So first walk the list once and write down the positions that do.

Now take the indices from left to right. When `i` moves one place right, its reach moves right too. A key position that is too far left for `i` is too far left for every later index. We can drop it for good.

So keep a pointer `p` to the first key position not dropped yet. At each index:

1. While key position `p` is before the start of the reach, move `p` forward.
2. If a key position is left and it is not past the end of the reach, `i` counts.

The picture below runs this on the same example. The grid now has a column for each key position only. Watch the first column: once position 3 is out of reach, it is crossed out for all the indices below.

<figure data-figure="sweep"></figure>

Each row has at most one coloured cell, because one look settles it. This is the two pointers technique: `i` walks the list, `p` walks the key positions, and neither ever goes back.

### Why one look is enough

The dropped key positions are all too far left. The first one left is the closest of the rest to the start of the reach. If it is past the end, every later one is too. If it is inside, one key is all the rule asks for.

Both ends of the reach count. A key exactly `k` places away is close enough, so drop a key position only when it is strictly before the start. Dropping it at the start itself fails on `nums = [1, 9, 1, 1, 1]` with `key = 9` and `k = 1`: index 2 goes missing.

The key positions can also run out. In the last step of the picture none is left, so check that `p` is still inside the list before reading it.

### Cost

Collecting the key positions is one walk over `nums`. In the sweep, `i` moves `n` times, and `p` moves at most once for each key position. That is O(n) time, whatever `k` is. The key positions can fill a list as long as `nums`, so it takes O(n) space.
