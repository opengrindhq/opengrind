## Combine chains two at a time, in rounds

Every top-level node starts a sorted chain. Collect those starting nodes first, since they are the only handles on the chains.

Combining two sorted chains is one pass. Keep a front node from each chain, take the one with the smaller value, link it onto the result, and advance that chain. When one chain runs out, link the rest of the other one on.

Do this in rounds. In each round, combine the chains in pairs: chain 1 with chain 2, chain 3 with chain 4, and so on. An odd chain out waits for the next round. Repeat until one chain is left, then read its values through the `child` pointers.

Take the first example: chains 4, 6, 8; 9; and 12, 13, 15, 20. Round one combines the first two chains into 4, 6, 8, 9. The third chain waits. Round two combines 4, 6, 8, 9 with 12, 13, 15, 20, giving 4, 6, 8, 9, 12, 13, 15, 20.

With N nodes and n top-level nodes there are about log n rounds, and each round touches every node once. Time is O(N log n). Space is O(n) for the list of chain starts, since the links are reused.
