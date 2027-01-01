## Check every group

We may pick two rectangles, or three, or all of them. That is a lot of choices, and each one has its own shared part to measure.

Start with the measuring. A point is inside both rectangles only if it is past both left edges and before both right edges. So the shared part runs across from the larger left edge to the smaller right edge. Up, it runs from the larger bottom edge to the smaller top edge.

The picture below finds the shared part of the first two rectangles in the first example, one direction at a time.

<figure data-figure="shared-part"></figure>

The shared part is a rectangle again. A square has to fit it both ways, so its side is the shorter of the width and the height.

Now try every group. Start from one rectangle and add others one at a time, cutting the shared part down with each. The picture below runs this on four rectangles. When rectangle 3 joins 1 and 2, the pink still shows what those two shared. The part all three share is under the green square, inside it.

<figure data-figure="every-group"></figure>

When a shared part has no room, adding more rectangles can't help, so those groups are skipped. That saves work here: seven of the eleven groups are looked at.

It doesn't save enough. If all the rectangles overlap, no group is skipped. Each rectangle is in the group or out of it, so `n` rectangles make about `2^n` groups. That is O(2^n) time, hopeless long before 1,000 rectangles. The space is O(n), for the group being built.

## Check every pair

Look again at the step where rectangle 3 joined 1 and 2. The new shared part lay inside the old one. That always holds: a third rectangle can cut the shared part, but never add to it.

So any square that fits in a bigger group's shared part also fits in the shared part of two of its rectangles. Groups of three or more never give a larger square. We only need every pair.

For each pair, take the two shared lengths:

- `width = min(right edges) - max(left edges)`
- `height = min(top edges) - max(bottom edges)`

The side is the smaller of the two. If it is positive, square it and keep the largest area.

The picture below takes the same four rectangles two at a time. Watch rectangles 1 and 2. They share the largest area, 14, yet only a small square fits in it.

<figure data-figure="every-pair"></figure>

### Why it's correct

Every pair is measured, and no bigger group can beat its own pairs. So the largest square can't be missed.

Two mistakes are easy to make:

- **Squaring a gap.** When two rectangles are apart in both directions, the width and the height are both negative. Squaring the side then turns it positive. Check that the side is above 0 first. On the test `stepped-apart`, code without the check returns 9, but the answer is 0.
- **Choosing by area.** The pair that shares the most area may share a long thin strip. On `thin-overlap-trap`, a strip 30 wide and 2 tall has area 60, but its square has area 4. Another pair shares a 6 by 6 patch, and its square has area 36.

### Cost

There are `n × (n - 1) / 2` pairs, and each takes constant work. That is O(n²) time. For 1,000 rectangles it is 499,500 pairs, which is quick. Only a few numbers are kept, so the space is O(1).

The side can reach almost 10^7, so the area can reach almost 10^14. In C++ and Java, hold the side in a 64-bit integer before squaring it.
