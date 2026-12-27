## Check every square that has already landed

A square may fall past some squares and stop on another. Where it stops depends on everything dropped before it.

The first idea is to store the height of the stack at every unit of ground. Then each drop reads the heights under it and takes the highest. But one square can be 1,000,000 units wide. A thousand of those means about a billion heights to read, then as many to write.

Most of that work repeats itself. All the ground under one square gets the same height, the square's top. So store each landed square once: where it starts, where it ends, and its top.

**A falling square stops at the highest top over the ground it covers, because that is the first thing it meets on the way down.** So we need the landed squares that share some of that ground, and the highest top among them. Call that height the base. It is 0 when nothing is in the way.

Two squares share ground when each one starts before the other ends. In code, that is `other_left < right and left < other_right`.

The picture below checks the first example. Watch the base rise when a landed square is in the way, and stay put when one only touches at its side.

<figure data-figure="one-check"></figure>

The new top is the base plus the side. Then the square joins the list, ready to stop later ones.

The answer isn't the new top, though. It is the tallest stack so far, so keep the best height seen and record that. The next picture drops five squares. Watch the fourth: it lands low, beside a taller stack, and the recorded height doesn't change.

<figure data-figure="every-drop"></figure>

### Why it is correct

Every landed square that shares ground with the new one gets checked, so nothing in its way is missed. A square buried under others is still in the list, but it does no harm. Whatever landed on it has a higher top. Where part of it is still uncovered, its own top is the right one to meet.

A gap left under a square stays empty. No later square can reach it, because they all come from above.

### The side that only touches

The comparisons must be strict. A square that ends at 9 and one that starts at 9 share no ground. With `<=` in place of `<`, the code stacks one on the other. The picture below runs that slip on `positions = [[5, 4], [9, 4], [1, 4]]`.

<figure data-figure="side-touch"></figure>

It returns `[4, 8, 8]`. All three squares belong on the axis, so the answer is `[4, 4, 4]`.

### Cost

Each square is checked against every square before it. For 1,000 squares that is about 500,000 checks, whatever their size. This is O(n²) time. The list of landed squares takes O(n) space.
