## Count the moves edge by edge

Every move crosses one edge, between a node and its parent. So the answer is the number of coins that cross each edge, added up.

Look at the branch below one edge. If it holds more coins than nodes, its surplus has to leave through that edge, one move per coin. If it holds fewer, the same number of coins must come in through that edge. Either way, the moves across that edge equal the gap between the branch's coins and its nodes.

The simplest method checks each branch on its own. For every node except the root, count the coins and the nodes below it, and add the gap. Every branch is counted again by each node above it, so this takes O(n²) time and O(n) space for the recursion. With at most 100 nodes that is fast.

## Settle each branch on the way up

The same answer comes from one walk. Each node reports its branch's surplus: its own coin, plus what each child reports, minus one for itself. A negative surplus means the branch is short and needs coins from above. Each child edge costs the absolute value of that child's surplus in moves. So the node adds both child costs to the total and passes its own surplus up.

Walk-through on `[1, 0, 2]`. The left leaf holds 0 coins, so its surplus is 0 - 1 = -1, which costs 1 move. The right leaf holds 2 coins, so its surplus is 2 - 1 = +1, which costs 1 move. The root then has surplus 1 + (-1) + 1 - 1 = 0 and adds nothing more. The total is 2 moves.

Each node is visited once and does constant work, so this takes O(n) time. The space is the recursion depth, O(h), where h is the height of the tree.
