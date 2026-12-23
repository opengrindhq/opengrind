## Walk from every tree

You may start anywhere, and the row doesn't show which start is best.

First, drop the story. Each tree gives one fruit, so the fruit picked is the number of trees walked. Two baskets means two kinds. So we want the longest stretch of neighbouring trees with at most two kinds.

The plain way tries every start. Walk right and keep a set of the kinds seen. Stop at the tree that brings a third kind. Every longer stretch from that start holds those three kinds too, so it can't fit.

The picture below walks the last example. The grid has a cell for every stretch: its row is the start, its column the end. Each step settles one row.

<figure data-figure="every-start"></figure>

No start is skipped, so the answer is right. But a walk can run to the end of the row. With 100,000 trees of one kind, that is about 5 billion steps. The time is O(n²). The set never holds more than three kinds, so the space is O(1).

The waste shows in the lower rows: later walks pass the same trees again.

## Slide a run across the row

When a third kind turns up, most of the walk may still be good. Only enough trees to lose one kind have to go.

So keep one stretch, from `left` to `right`, and never start again. It is called a window. Take in one tree at a time on the right. When that makes three kinds, drop trees from the left until two are left.

How do we know when a kind is gone? Dropping one tree may not be enough, because the same kind can appear again further in. So keep a count for each kind in the window. Dropping a tree lowers its count. At zero, the kind has left, and we remove it.

The picture below shows only those moments. Watch the counts: the first drop leaves more trees of the same kind, so a second drop is needed.

<figure data-figure="make-room"></figure>

Now the whole run, beside the same grid. This time each step settles a column: every stretch that ends at `right`.

<figure data-figure="window"></figure>

This is a sliding window, with a map of counts to say when it fits.

### Why nothing is missed

`left` passes a start only when the stretch from there to `right` holds three kinds. Adding more trees can't take a kind away. So that start is finished, and `left` never has to go back.

`left` also stops as soon as two kinds remain. So the window is the longest stretch that fits and ends at `right`. The best stretch ends at some tree, and we measure the window at every tree.

### The traps

**Starting again at the third kind.** On `[3, 0, 1, 0, 1, 2]`, a new run at tree 2 forgets the 0 before it, and the result is 3. The answer is 4, from `0, 1, 0, 1`.

**Keeping only the tree just before it.** On `[3, 0, 1, 1, 1, 2, 2]`, all three 1s can stay when the first 2 arrives. Keeping one of them gives 4. The answer is 5.

**Leaving a kind in the map at zero.** The map still has three keys, so the loop never stops dropping trees, and runs off the end of the row.

### Cost

There is a loop inside a loop, but `left` only moves forward. Each tree enters the window once and leaves it at most once. That is at most `2n` moves, so the time is O(n). The map never holds more than three kinds, so the space is O(1).
