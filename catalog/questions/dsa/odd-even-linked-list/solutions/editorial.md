## Find each node again from the head

Count the nodes. Build the new order as the odd positions followed by the even positions. For each position in that order, walk from the head to find the node, then link the nodes in the order they were found. Each walk starts at the head, so the total work is O(n²) time, about 50 million steps at 10,000 nodes. The array of found nodes makes the space O(n). It is a fine first idea at this limit, but it grows quickly with length.

## Collect the nodes, then relink

Store every node in an array. The answer is the array's odd-index entries followed by its even-index entries, so the links can be written in one pass. This is O(n) time and O(n) space.

## Two chains, joined at the end

Think of the odd-position nodes and the even-position nodes as two separate chains. Start with the first node as the odd chain and the second as the even chain. Each odd node links past the even node that follows it, and each even node links past the odd node that follows it. Both chains keep their order. When the even chain runs out, the end of the odd chain links to the first even node.

Walk through `[5, 6, 2]`. The odd chain starts at 5 and the even chain at 6. The loop links 5 to 2, and 2 is the last odd node. The even chain then ends, and the odd chain is joined to 6. The result is `5, 2, 6`.

Each node is visited once and no extra list is stored, so this is O(n) time and O(1) extra space.
