## Search for the next free spot

The list says which value comes next. It doesn't say which node that value hangs from, and that is what we have to work out.

We can look for it. Start with the root. For each later value, read the tree level by level, left to right, and stop at the first node with a free side. Fill its left side first, then its right. The nodes still to be read wait in a queue, a line where the first one in is the first one out.

The picture below builds the six-value example this way. Watch the rows of looks: each one starts at the root again.

<figure data-figure="search-again"></figure>

This is correct, because it fills the spots in exactly the order the question asks for. But it keeps passing nodes that are already full. The value at position `k` passes about `k / 2` of them. For 100,000 values that is about 2.5 billion looks, or O(n²) time. The queue takes O(n) space.

## Link each position to its children

The tree is filled in the order of the list, with no gaps. So a node's position in the list already fixes where its children are.

Follow the picture below. The root's children take the next two places. The children of position 1 take the two after that, and so on. Each parent takes its pair in turn.

<figure data-figure="child-places"></figure>

So what comes before the children of position `i`? The root takes one place. Each of the `i` parents before position `i` takes two. That fills `2i + 1` places, numbered `0` to `2i`. The left child is therefore at `2i + 1`, and the right child at `2i + 2`.

Now no search is needed. Make a node for every value first. Then go through the positions once, and link each node to those two positions if they exist. This numbering is the usual way to store a complete tree in an array, and a binary heap uses it too.

In the picture below, the top row shows the positions being computed. The lines appear between the nodes as they are linked.

<figure data-figure="link-children"></figure>

### Why it's correct

Every position except 0 is the left or right child of exactly one earlier position. An odd position `k` is a left child, of `(k - 1) / 2`. An even one is a right child, of `(k - 2) / 2`. So every node is linked once, and position 0 is the root.

### Two checks, not one

The two children need separate checks. When the count is even, the last parent has a left child but no right one.

The same parent breaks a loop that stops early. Nodes near the end have no children, so stopping before `(n - 1) / 2`, rounded down, looks safe. The picture below shows what it leaves out.

<figure data-figure="stops-early"></figure>

On `values = [-5, -10, 0, 10]` that loop loses the 10. Stopping before `n / 2`, rounded down, is safe. So is going through every position, which costs a little more and is harder to get wrong.

### Cost

We make `n` nodes and visit each once, with two sums and two checks. That is O(n) time. The list of nodes takes O(n) space, on top of the tree itself.
