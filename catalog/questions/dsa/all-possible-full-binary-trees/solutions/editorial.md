## Split the leftover nodes and pair subtrees

Drawing the trees by hand works for 5 nodes, which make only 2 shapes. For 19 nodes there are 4,862. It is easy to miss one, or to draw one twice.

So don't draw whole trees. Ask only how many nodes go on each side of the root. The root takes one node, and the two sides share the rest.

Not every share can work. The picture below lists every way to share the nodes of a 7-node tree. Watch which rows lose their sides.

<figure data-figure="shares"></figure>

Each side must itself be a full tree, and a full tree always has an odd number of nodes. A single node is 1. Anything larger is 1 plus two odd sides, which is odd again. So the left side can have 1, 3 or 5 nodes, and the right side gets what is left. An even `n` has no full trees, and the answer is an empty list.

Now take one share, such as 1 on the left and 5 on the right. The right side can be any full tree of 5 nodes. How do we find those? It is the same question with a smaller number, so the function asks itself. The asking stops at size 1, a single node.

Neither side limits the other. So hang every left tree with every right tree under a new root. The picture below does this for each share of 7 nodes. Watch the two 5-node trees as orange sides, then one of them come back as a blue side.

<figure data-figure="pairs"></figure>

Splitting a problem into separate parts and joining their answers is called divide and conquer.

### Build each size once

The same small sizes are asked for again and again. So keep the finished list for each size, and read it back the next time. Keeping answers like this is called memoization. In the picture below, a green box is a size that was read back.

<figure data-figure="reuse"></figure>

For 19 nodes, this makes 6,917 joins. Building every size afresh would make 26,928.

### Why each tree appears once

Take any full tree with more than one node. Its two sides are full trees, so their sizes are odd and we try that share. Both sides are in our lists, so their pair gets joined. Nothing is missed.

Nothing repeats either. Trees from different shares have left sides of different sizes. Within one share, two different pairs differ on at least one side.

### Two easy mistakes

The sides need not be the same size. Trying only the even share gives 1 tree for `n = 7`, and the answer has 5.

Use all the pairs. Joining the first left tree with the first right tree, the second with the second, and so on gives 3 trees for `n = 7`.

### Cost

Let `T` be the number of trees in the answer. It grows close to fourfold for every two nodes added, and no method can avoid making that many trees.

Each join makes one node, because trees share their sides instead of copying them. All the joins together, smaller sizes included, take O(T) time. Writing the trees out takes `n` steps for each, so that adds O(n · T).

The nodes and the kept lists take O(T) space. The calls go about `n / 2` deep.
