## Find each node's entry from the front

A leaf is easy to define and hard to spot here. The list never says "leaf". It holds child counts and values, mixed together, and a 5 could be either.

But each node has an entry of its own: its child count, then its children's values. A count of 0 means a leaf. So the simplest plan takes the nodes one by one, finds each node's entry, and keeps the node if its count is above 0.

Where is a node's entry? Entries have different lengths, so we can't jump to it. We start at the front and step over every entry before it. While we are there, we also give its children a level, one more than its own.

The picture below runs this on a small tree. Each row of the grid is one node's search. Watch how many blue cells pile up before each green one.

<figure data-figure="from-the-front"></figure>

The answer is right, because every node's own count is read. But the last node steps over all the others, and so does nearly every node before it. With 50,000 nodes that is about 1.25 billion steps. The time is O(n²). The values, levels and answer take O(n) space.

## Keep the children that are not leaves

The entries come in the same order as the nodes are named. So when we finish one entry, the next one belongs to the next node. There is no need to go back to the front.

Read the list once, and keep a list of children for each node. In the picture below, each step reads one entry and fills in that node's children.

<figure data-figure="read-once"></figure>

Now a leaf is a node whose list of children is empty. We never change these lists, so they always describe the given tree.

Then walk the tree one level at a time. Start with the root, if it has children. For each node on the level, look at its children. Follow a child only if its own list is not empty. The nodes we follow make up the next level.

Watch the last step below. Node 8 is kept, although its only child is a leaf.

<figure data-figure="check-children"></figure>

Walking level by level like this is called breadth-first search, or level-order traversal.

### Why it is correct

Each kept node was checked once and has a child in the given tree, so no leaf gets in. No node is lost either. Everything above a non-leaf has a child too, so the walk reaches it. Children are read from left to right, so each level comes out in order.

### Two traps

The first trap is to look for leaves again after removing some. The picture below does that. Node 8 has lost its only child, so the second look removes it too.

<figure data-figure="second-look"></figure>

The question removes leaves once, all together. On this tree the second look returns `[[3], [7]]`, and the right answer is `[[3], [7], [8]]`.

The second trap is the root. No parent checks it, so we must check it ourselves. For `[7, 0]` the root is a leaf, and the answer is an empty list.

### Cost

Reading the list touches each number once. The walk checks each child at most once. So the time is O(n) for `n` nodes. The values, the lists of children and the answer take O(n) space.
