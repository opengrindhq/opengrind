## Copy the ends, then read a line

Checking one tile is easy: look left, look right, and count it if both are different. The hard part is the two ends of the list. The first tile has nothing written on its left, and the last has nothing on its right.

On the ring they do have neighbours: each other. So write them in. Put a copy of the last tile in front of the list, and a copy of the first tile at the back. Now every tile has a box on each side, and one plain loop can check them all.

The picture below does this on the third example. The blue boxes are the copies. They are only looked at as neighbours, never as a middle.

<figure data-figure="pad-ends"></figure>

It is correct, because every real tile is the middle exactly once. Each tile takes two comparisons, so the time is O(n). But we stored the whole list again to add two boxes. That is O(n) space.

## Check each tile against its two neighbours

The copies only repeat tiles we already have. So go and read the real ones: **the tile before the first is the last one, and the tile after the last is the first.**

One expression finds both. The tile after `i` is at `(i + 1) % n`. The `%` gives the remainder after dividing by `n`, so position `n` turns back into 0. The tile before `i` is at `(i - 1 + n) % n`. For tile 0 that is `n - 1`, the last tile. No tile needs a special case.

The picture below walks the same ring without copies. Watch the first and last steps: both look along the link that joins the last tile to the first.

<figure data-figure="ring-walk"></figure>

### Why nothing is missed

Every group has one middle tile, and the loop makes each tile the middle once. So each group is checked once, and none is counted twice. The test is the definition itself: the middle differs from the tile before it and the tile after it.

### The traps

**Reading the ring as a line.** A loop from the second tile to the second to last never goes out of range, so it looks safe. But it skips two middles. The picture below runs it on `colors = [0, 1, 1, 1, 1]`, where the only group has tile 0 in the middle.

<figure data-figure="never-the-ends"></figure>

**Forgetting the `+ n`.** In Python `(0 - 1) % n` is already `n - 1`. In C++, Java and JavaScript it is -1, which is no tile at all. Adding `n` first works in every language.

**Accepting one different side.** The middle must differ from both. With "or" in place of "and", `[1, 0, 1, 1, 0, 1]` gives 6, but the answer is 2.

### Cost

There are `n` middles with two comparisons each, so the time is O(n). Only the count and a few values are stored, so the space is O(1).
