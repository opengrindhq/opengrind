## Walk up from each leaf

For each leaf, walk up to node `0`. Alice reaches a gate after as many seconds as it is steps from `0`. Bob reaches it after as many seconds as it is steps from his start. The gate gives Alice its full amount if she is first, half if they arrive together, and nothing if Bob is first. Keep the best total over all leaves.

This is correct. But a long path is walked again for every leaf below it, so the time is O(L × d) for `L` leaves at depth `d`, and O(n) space.

## One pass from the root

Bob's walk is a single path from his start up to node `0`, so his time at each gate on it is known up front. Every other gate is never reached by Bob.

Now go down the tree once, from node `0`. Each node's total is its own share plus its parent's total, so a shared prefix is added only once. Take the best total at any leaf. That is O(n) time and O(n) space.

Take the first example, `edges = [[0,2],[2,1],[0,3],[3,4]]`, `bob = 1`, `amount = [6,-4,8,2,-6]`. Bob's times are 0 at node 1, 1 at node 2, and 2 at node 0. Leaf 1 is reached through nodes 0, 2 and 1. Node 0 is Alice's alone, so she takes 6. Node 2 is reached at second 1 by both, so she takes half of 8, which is 4. Node 1 was opened by Bob at the start, so it gives nothing. Leaf 1 totals 6 + 4 = 10. Leaf 4 totals 6 + 2 - 6 = 2. The answer is 10.
