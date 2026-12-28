## Walk each node's descendants

A node has to beat the average of everything below it, not only of its children. So one check can depend on a large part of the tree.

The simplest way is to do each check on its own. For each node, walk all of its descendants, count them and add up their values.

There is no need to divide. For a node with something below it, `value > sum / count` says the same as `value × count > sum`, because the count is positive. That stays in integers, so nothing is rounded.

The picture below checks every node of the fourth example. Watch nodes 4 and 5: they turn blue again for each node above them.

<figure data-figure="every-node"></figure>

This is correct, because every node is compared with all of its descendants. But on a path of 100,000 nodes, the walks visit about 5 billion nodes. That is O(n²) time in the worst case, and O(n) space.

## Bottom-up totals

By the time we check the root, we have already walked almost everything below it. Its children could tell it what they found. What should they say?

An average is not enough. The picture below shows the two sides of the root in the fourth example, and what goes wrong when their averages are averaged.

<figure data-figure="two-sides"></figure>

**Two averages can't be combined without their sizes, but sums and counts simply add.** A node and everything below it is called its subtree. So each node hands its parent two numbers: the sum and the count of its subtree.

That works only if the children finish first. Visiting every node after its children is called post-order. To get such an order, list the nodes from the root down, each parent before its children. Then read the list backwards.

In the picture below, each box starts as the node alone and grows as its children hand up their numbers. When a node's turn comes, taking the node itself out of its box leaves exactly what is below it.

<figure data-figure="hand-up"></figure>

One node that fails settles the answer, so the pass can stop there. The second example stops at its second check:

<figure data-figure="early-stop"></figure>

### Why it's correct

When a node's turn comes, all its children have handed up their numbers. Each child's subtree was complete by then, for the same reason. The children's subtrees share no nodes, and together they hold every descendant. So the sum and count below the node are exact, and every node gets its own check.

### Near misses

**Letting a tie pass.** On `two-nodes-equal`, the root holds 5 and the average below is 5. The rule says strictly greater, so the answer is `UNSTABLE`.

**Dividing and rounding.** In the fourth example, node 2 holds -1 and the average below it is -1.5. Integer division in C++ and Java rounds that toward zero, to -1, and the node wrongly fails.

**Small integers.** A value of 10⁹ times a count near 10⁵ is about 10¹⁴, past 32 bits. Use 64-bit integers for the sum and the product.

**Going by node number.** A child may have a smaller number than its parent. In the fourth example, counting down from the largest number checks the root before node 0 has reported.

**Recursion.** A recursive version works the same way. But on a path of 100,000 nodes it nests 100,000 calls, which can overflow the call stack. The stored order needs no nesting.

### Cost

Building the order visits each node once, and so does the pass back. That is O(n) time. The child lists, the order, the sums and the counts take O(n) space.
