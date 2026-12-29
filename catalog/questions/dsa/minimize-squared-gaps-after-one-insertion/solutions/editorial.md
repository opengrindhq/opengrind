## Try every cut of every gap

You can insert any number at any position, so there seem to be endless choices. Most of them can be thrown out.

Put a number between two neighbours. Only the gap between those two changes: it is cut into two pieces. Every other gap stays as it was. So we can judge each gap on its own, by how much a cut saves.

Two kinds of insertion never help. A number at either end adds a new gap and removes nothing. A number outside the range of its two neighbours makes one piece longer than the whole gap was.

That leaves the cuts inside a gap. A gap of 3 can be cut into 0 and 3, 1 and 2, 2 and 1, or 3 and 0. Try them all, for every gap, and keep the most that any cut saves.

The picture below does this on the first example. Each row is one gap. Watch where the green cells fall, and which rows save the most.

<figure data-figure="every-cut"></figure>

It is correct, because every useful insertion is tried. But a gap can be 20,000 wide, and there can be 99,999 gaps. That is up to 2 billion cuts. With `g` as the widest gap, the time is O(n × g) and the space is O(g), for one row of cuts.

## Split the widest gap

In that grid the green cells sit in the middle of each row, and the widest gaps save the most. Both are true for every list, and a square shows why.

A gap of 7 costs 7 × 7, the area of a square. Cutting the gap cuts the side of the square. We then pay only for a small square on each piece. The two strips beside them are what we save.

<figure data-figure="gap-square"></figure>

Each strip is one piece times the other. For a fixed gap, that product is largest when the pieces are as equal as they can be. So the best cut is in the middle.

The saving is then half the gap's square, rounded down. For 7, half of 49 rounded down is 24, the two strips of 12.

A wider gap has a bigger square, so half of it is never smaller. The last step of the picture sets a gap of 4 beside the gap of 7. That is the greedy choice: cut the widest gap, and no other cut can beat it.

So one pass is enough. Add up the squares, remember the widest gap, and take off its saving at the end. Watch the green mark in the picture below: it is the gap we would cut if the list stopped there.

<figure data-figure="widest-gap"></figure>

The last gap ties with the first, at 3. Cutting either one gives 18, for example by inserting 2 between 1 and 4.

### Where it goes wrong

An odd gap has no two equal whole pieces. On `[0, 3]` the best pieces are 1 and 2, which cost 5. Code that rounds 3 / 2 down and squares it twice counts pieces of 1 and 1, and returns 2.

A gap is a size, so take the absolute value before comparing. On `[6, 1]` the difference is -5. Without the absolute value the widest gap stays 0, and nothing is saved.

The total can reach about 40 trillion, so it needs a 64-bit integer.

### Cost

Each pair of neighbours is read once, with constant work, so the time is O(n). Only the total and the widest gap are kept, so the space is O(1).
