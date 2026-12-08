## Write level by level, with a placeholder for each gap

Walk the tree breadth first, starting from the root. For each node, write its value. For a missing node, write a placeholder. Every node that exists adds two entries to the walk, its left and its right child, so the string records the shape as well as the values. Both methods use O(n) time, and the queue holds at most about n entries, so the space is O(n).

Take the first example, `[10, 5, 15, null, null, 12, 20]`. The walk writes 10, then its children 5 and 15. Node 5 has two gaps, which show up as the two `#` tokens after 15. Next come 15's children, 12 and 20, and the last four tokens are the gaps under 12 and 20. The string is `10,5,15,#,#,12,20,#,#,#,#`. Reading it back takes the same walk: 10 is the root, the next two tokens are its children, and each token after that fills the next free child slot of a node already built.

A depth-first walk can write the same kind of string, but the reader then has to rebuild the tree in the same depth-first order. The level-by-level walk keeps the reader and writer in step with one queue, which is easier to get right.
