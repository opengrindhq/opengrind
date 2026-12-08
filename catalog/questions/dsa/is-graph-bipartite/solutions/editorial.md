## Try every split of the nodes

Each node goes in group A or group B, so there are 2 to the power `n` ways to split them. Try each split, and check whether every link joins the two groups. If one does, the answer is true; if none does, it is false.

This is correct, and it is simple. But the number of splits doubles with every node. For 4 nodes there are 16 splits, and for 100 nodes there are about 10^30. Each split also costs a pass over the links, so the time is O(2^n × (n + m)), where m is the number of links. It only works for a handful of nodes.

## Two colours, walking outward from each piece

Give a node a colour, 0 or 1. Each of its neighbours must have the other colour. So once one node's colour is set, the colours of every node in its piece are forced. Walk outward from a node with a queue, giving each new neighbour the other colour. If a link joins two nodes of the same colour, no split works, so return false.

Walk the first example, `[[1, 2], [0], [0, 3], [2]]`. Node 0 gets colour 0. Its neighbours 1 and 2 get colour 1. Node 1 has only the link to 0, which is a different colour, so it is fine. Node 2 links to node 0, a different colour, and to node 3, which gets colour 0. Node 3 links back to node 2, also a different colour. Every link joins the two colours, so the answer is true.

Pieces with no link to node 0 are not reached from it, so the outer loop starts a new walk from any node still uncoloured. Each node is coloured once and each link is checked from both ends, so the time is O(n + m), where m is the number of links. The space is O(n) for the colours and the queue.
