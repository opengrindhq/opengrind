## Try every pair of nodes

Collect every node. For each pair, swap their values and read the tree in order. If the values now rise, keep the swap. If not, swap back and try the next pair.

Only one pair of values fixes the tree, so the first pair that works is the answer. The check reads all n nodes, and there are about n²/2 pairs. The time is O(n³) and the space is O(n). This is correct, but too slow for 1,000 nodes.

## Collect the nodes in order, then fix the breaks

Walk the tree in order and write the nodes down. A search tree gives values that rise. With two values traded, there are one or two places where a value is bigger than the one after it. Call each place a break.

Take the second example, `[2, 5, 7, 1, 4, 6, 9]`. In order the values are 1, 5, 4, 2, 6, 7, 9. The first break is 5 then 4, and the last break is 4 then 2. Swap the first value of the first break (5) with the second value of the last break (2). The values become 1, 2, 4, 5, 6, 7, 9, which rise.

If the traded values were neighbours in order, there is only one break, so it is both the first and the last. The same rule swaps its two values.

The time is O(n) and the list costs O(n) memory.

## Walk in order with temporary links

The list can be avoided with the Morris walk. When a node has a left subtree, link the last node of that subtree back to this node, so the walk can climb back up without a stack. The link is removed when the walk returns through it, so the tree keeps its shape.

While walking, compare each node with the one visited just before it. At the first break, remember the earlier node as the first wrong one. At every break, remember the later node as the second wrong one. At the end, swap the two values.

On the second example the walk visits 1, 5, 4, 2, 6, 7, 9. At 5 the node before it is 1, which is smaller, so nothing happens. At 4 the node before it is 5, which is bigger, so 5 is the first wrong node and 4 the second. At 2 the node before it is 4, so 2 becomes the second wrong node. The swap is 5 and 2.

Each node is visited a constant number of times, so the time is O(n), and the extra space is a few pointers, O(1).
