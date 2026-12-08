## Collect the nodes, then link them

Walk the list once. Put each node into an odd list or an even list, in the order they are met. Then put the odd nodes in front of the even nodes, link each node to the next one in that combined order, and end the chain with null.

Walk through `[4, 7, 2, 9, 5]`. The walk puts 4 and 2 in the even list, and 7, 9 and 5 in the odd list. The combined order is 7, 9, 5, 4, 2, and relinking gives `[7, 9, 5, 4, 2]`.

This takes `O(n)` time, but `O(n)` space for the two lists of nodes.

## Two chains, one walk

Keep the odd chain and the even chain as they grow. Each chain needs only a head and a tail. Walk the list once, and attach each node to the tail of its own chain. The node's own next pointer is saved before the walk moves on, because attaching changes it.

When the walk ends, end the even chain with null, since its last node may still point at a node that has moved. Then join the odd tail to the even head. If there are no odd nodes, the even chain is the answer.

Walk through `[4, 7, 2, 9, 5]` the same way. The odd chain grows 7, then 7, 9, then 7, 9, 5. The even chain grows 4, then 4, 2. The end of the walk cuts the even chain after 2 and joins the odd tail, 5, to the even head, 4. The answer is `[7, 9, 5, 4, 2]`.

This takes `O(n)` time and `O(1)` space: each node is attached once, and only four pointers are kept.
