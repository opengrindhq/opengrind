## Insert each value into the tree

The tree is not given. We only have the order the values arrive in, and that order decides how deep the tree gets.

The plain way is to build it. The first value is the root. Every later value starts at the root and walks down: left past a larger node, right past a smaller one. It takes the first empty spot, and we count the levels on the way.

The picture below does this for the third example, one comparison at a time.

<figure data-figure="walk"></figure>

Four inserts took eight comparisons here. How bad can it get? When the values arrive in rising order, every value goes right of all the others. The tree is one long chain, and each insert walks the whole of it. For 100,000 values that is about 5 billion comparisons.

So the time is O(n · d), where `d` is the depth of the tree, and O(n²) when it is a chain. The space is O(n) for the links.

## Depth from the neighbours

We only want depths. Can we tell where a value lands without walking there?

Take a new value `x`. Among the values already in the tree, only two matter: the nearest smaller one and the nearest larger one. The new value always lands right under one of them, the deeper of the two. So its depth is one more than the larger of their two depths.

The picture below draws the tree on a grid, with a column for each value and a row for each depth. The shaded gap runs between the two neighbours. Watch 4 and 3: one hangs under its smaller neighbour, the other under its larger one.

<figure data-figure="nearest-two"></figure>

### Why it hangs under the deeper one

When two values sit in different branches, the node where the branches part lies between them. No value in the tree lies between our two neighbours. So they can't be in different branches: one is above the other, on the same path down.

Say the smaller neighbour is the lower one. Any value on its right side would lie between the two, so that side is empty. No node separates `x` from its two neighbours either, so the walk for `x` follows the same path down to that spot. The other case is the mirror image.

A missing neighbour counts as depth 0. Checking only one side is the usual slip. On `arr = [1, 3, 2]`, looking only at smaller values puts 2 at depth 2, but it hangs under 3, at depth 3.

### Finding the two neighbours

Searching for the nearest values at every insert is slow or needs a balanced tree. Going backwards is easier.

Put all the values 1 to `n` on a line, in order. The last value inserted came after all the others, so its neighbours on the line are the two we want. Note them and take the value out. Now the same is true of the value inserted just before it.

To take a value out in one step, each value keeps a link to the one before it and the one after it on the line. This is a doubly linked list. Two extra ends, 0 and `n + 1`, stand for "nobody on this side".

<figure data-figure="take-out"></figure>

The code runs this pass first. Then it goes through `arr` from the front and fills in the depths. By then both neighbours of a value already have theirs, because they were inserted earlier.

### Cost

Each value is taken out once and gets its depth once, with constant work each time. That is O(n) time, whatever the shape of the tree. The links, the notes and the depths are a few lists of `n + 2` numbers, so the space is O(n).
