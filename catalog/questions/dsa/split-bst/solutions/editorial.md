## Split each subtree as you go down

The two groups of values can be tangled together. A small node can sit under a large one, which sits under a small one again. So we can't cut the tree in one place.

We could visit every node, sort them into two groups, and build two new trees. That looks at all `n` nodes, and it has to work out the old shape again. A tree built from the values alone can easily come out different. In `balanced-split`, adding the small values in sorted order gives the chain 2, 4, 6. The answer needs 4 on top.

The search order saves most of that work: **one look at a node settles a whole side**. Take a node at most the target. Everything on its left is smaller still, so that side goes to the first tree with it, untouched. Only its right side can hold both kinds. A node above the target is the mirror image: its right side goes with it, and only its left side can be mixed.

The picture below walks the fourth example, where the target is 5. Watch which side takes the node's colour, and which links get cut.

<figure data-figure="one-path"></figure>

The mixed side is a smaller tree with the same question. So let a function split it and hand back two pieces: the top of its small part and the top of its big part. A function that calls itself on a smaller input like this is recursion.

What does a node do with the two pieces? One piece belongs in its own tree, and it hangs that piece on the side it just split. The other piece belongs in the other tree, so it passes that one up.

The picture below shows the same calls as they finish, from the bottom up. Watch 4 go under 3, and 6 go under 8.

<figure data-figure="fit-back"></figure>

### Why it's correct

A piece that came from a node's right side holds only larger values, so it can hang on the right again. The left side works the same way. So both trees keep the search order.

A link changes only where a parent and its child go to different trees. In the picture, 4 stays the parent of 5, because both are blue.

### Two traps

A subtree can't be moved whole just because its top node is small. In `straddle-trap`, 10 is within the target of 12, but 20 and 15 below it are not.

A value equal to the target belongs in the first tree. Compare with `<=`. In `single-equal`, using `<` returns the only node in the wrong tree.

### Cost

Each call goes one level down and does constant work. So the time is O(h), where `h` is the height of the tree. Each open call waits on the call stack, the memory that tracks unfinished calls, so the space is O(h) too. In a balanced tree `h` is about log n. In a chain it is `n`.
