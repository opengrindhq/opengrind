## Insert each node into a sorted chain

Start with an empty chain that is already sorted. Take each node of the input in turn, and splice it into the chain after the last node whose value is at most its own. Only links change, so no values are moved.

This is correct, but finding the spot for each node means walking most of the sorted chain. In the worst case, every new node goes at the end, so the work is about n squared divided by two steps: O(n^2) time, O(1) space. With 100,000 nodes that is far too slow.

## Three chains, joined in order

Keep a head and a tail for each value: one for the 0s, one for the 1s, one for the 2s. Walk the list once. Detach each node, set its next link to nothing, and attach it to the end of the chain for its value. Then join the chains in order: the 0 chain, the 1 chain, the 2 chain. Skip any chain that is empty, and remember the last node of the last chain you joined.

Take the first example, `[1, 0, 2, 1, 0]`. The 0 chain collects the 0 at position 1, then the 0 at position 4. The 1 chain collects the 1 at position 0, then the 1 at position 3. The 2 chain has the single 2 at position 2. Joining them gives `0, 0, 1, 1, 2`.

Each node is touched a constant number of times, so the time is O(n), and the space is O(1) because only six pointers are kept.
