## Insert, then repair on the way up

Putting a value into a search tree is easy. Keeping every node's two sides within one level of each other is the hard part.

Start with a plain search tree. Go left when the value is smaller than the node's value, otherwise go right, and hang it at the empty place you reach. The picture below does this with rising values, then shows the tree we want instead.

<figure data-figure="chain"></figure>

Without repairs the result is a chain. With 10,000 rising values, the last insert walks past 9,999 nodes, and all the inserts together take about 50 million steps. The shape is wrong too.

So the tree needs repairs. A slow way is to measure every node's height again after each insert, then repair any node whose sides differ by two. That looks at up to 10,000 nodes per insert.

**An insert can only change heights on its own path.** Everything off the path from the root to the new leaf is as it was. So store each node's height, and walk back up that path, updating as you go. Call a node lopsided when the heights of its two sides differ by two. Only the first lopsided node you meet needs a repair.

### The outer side: one lift

Look at the lopsided node and its child on the taller side. If the new value went down the outer side of that child, lift the child. That means left of a left child, or right of a right child. The picture below inserts 6. Watch 4 go up and 3 change parent.

<figure data-figure="one-lift"></figure>

This move is called a **rotation**. It changes a few links, however big the tree is.

### The inner side: two lifts

If the new value went down the inner side, one lift is not enough. The taller part lies between the two nodes, so a lift only hands it across. The picture below shows that first, then the two lifts that work.

<figure data-figure="inner-case"></figure>

The first lift moves the extra level to the outer side. The second is the lift you already know.

Here is the whole run on the second example.

<figure data-figure="build"></figure>

### Why it's correct

A lift keeps the search order: the part that changes parent lies between the two nodes that swap places. A repair also gives that part of the tree the height it had before the insert. So no node above it can become lopsided, and one repair per insert is enough.

### Three traps

- Using one lift for every case fails `zigzag-trap`.
- Update the lower node's height before the lifted node's, because the second is worked out from the first. The wrong order fails `rising-short` when a right child is lifted, and `falling-short` when a left one is.
- When picking the case, an equal value counts as going right, as it did on the way down. On the right side, writing `>` where the code has `>=` breaks `all-equal`. A later lift may still leave an equal value on the left.

### Cost

A balanced tree of N nodes has about log N levels. Each insert walks down and back up once, so it takes O(log N) time, and all of them take O(N log N). That is at most 18 levels for 10,000 values, not 10,000. The nodes and their heights take O(N) space.
