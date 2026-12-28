## Merge the covered intervals of every band

If no squares overlapped, we could add up their areas. But a shared part must count once, and up to 50,000 squares can overlap in any way. The area below a line is then hard to see.

So let's cut the odd shape into parts that are easy to measure. The picture below shows where to cut.

<figure data-figure="cuts"></figure>

Between two neighbouring cuts, no square starts or ends. So the covered width is the same all the way up the band, and the band's area is that width times its height.

The picture below adds up the bands. Watch the purple part, where two squares overlap: it turns green once, like everything else.

<figure data-figure="bands"></figure>

### Finding the covered width

Each square that crosses a band covers a span of x. Adding the spans' lengths would count shared width twice. Instead, sort the spans by where they start, and join the ones that meet into blocks. This is known as merging intervals.

<figure data-figure="join"></figure>

A joined block ends at the further of the two ends. In `mixed-five`, a small square's span lies inside a bigger one. Taking the small one's end would lose covered width.

### Finding the line

Now we know every band's area, and the total. Climb from the ground until a band would bring the area below to half or more. The line is in that band.

Inside a band the width is fixed, so each unit of height adds the same area. One division tells us how far up to go: the missing area over the covered width.

<figure data-figure="climb"></figure>

Two squares can have an empty stretch between them, as in `far-apart-pair`. Any height in the gap may then split the area evenly, and we want the smallest. So stop as soon as the area below **reaches** half. This also means we never divide by an empty band's zero width.

### Cost

There are fewer than `2n` bands. Each one looks at all `n` squares and sorts the spans it finds. That is O(n² log n) time, about 5 billion checks for 50,000 squares, which is too slow. The space is O(n).

## Sweep the edges with a covered-width tree

The bands are fine. The waste is in rebuilding the covered width for each one. But each square changes that width at only two heights: where it starts and where it ends.

So move a line up through the edges, and keep its covered width up to date. A bottom edge adds a square's stretch of x, and a top edge takes it away. Moving a line and stopping only at the edges is called a sweep line.

We need to change a stretch and read the whole width, both fast. A **segment tree** does this. Its leaves are the pieces of the x axis between neighbouring sides, and each node above joins two. Every node keeps two numbers:

- **A count** of the squares that were placed on this node because they cover all of it.
- **Its covered width.** With a count above 0, that is its full width. Otherwise it is what its two children cover together.

The picture below sweeps the same three squares. Watch the node for 0 to 5 when its square ends.

<figure data-figure="sweep"></figure>

That node's count drops to 0, but another square is still counted on the leaf for 1 to 5. So the node falls back to what its children cover, and 4 stays covered. No other square had to be looked at.

### Why it is right

A square's stretch splits into a few nodes that don't overlap, and its top edge takes the count off exactly those nodes. So a node's count is above 0 just while some square placed on it is still open. The top node adds up the rest, so it always holds the covered width of the line.

Each width goes with the band above its edge. Then the climb to half is the same as before.

### Cost

There are `2n` edges to sort. Each one changes O(log n) nodes, so the time is O(n log n). The tree and the bands take O(n) space.

Areas reach 10^15, so keep them in 64-bit integers. In JavaScript, plain numbers are still exact at that size.
