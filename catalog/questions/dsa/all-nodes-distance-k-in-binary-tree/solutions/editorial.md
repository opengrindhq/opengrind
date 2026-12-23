## Compare root paths for every node

A tree links each node to its children, but some of the answers may be above `target`, or across from it. Going down from `target` misses them all. The picture below tries it on the first example.

<figure data-figure="only-down"></figure>

The root can reach every node by going down, so start there instead. Find the path from the root to `target`, and the path from the root to some other node. The two paths begin together, then split. The last node on both is where a route from one node to the other turns: up from `target` to it, then down to the other node.

So the distance is the edges up plus the edges down. Work it out for every node, and keep those where it is `k`. In the picture below, `up` counts the blue nodes and `down` the orange ones.

<figure data-figure="root-paths"></figure>

This is correct, because two nodes in a tree have only one route between them, and we measure it for every node.

### Cost

Finding one path can walk the whole tree, and we do it once for each of the `n` nodes. So the time is O(n²), and the paths and the nodes still to visit take O(n) space. With 500 nodes that is fast enough, but most of the nodes measured are nowhere near `target`.

## Parent links, then a walk outward from target

Walking out from `target` would meet the near nodes first. The only thing missing is the way up. So visit every node once, from the root, and write down the parent of each child in a map, `parent`. The next two pictures use the fourth example.

<figure data-figure="parents"></figure>

Now each node has up to three links to follow: left child, right child and parent. Start with a layer that holds only `target`. Follow every link from every node in the layer, and the new nodes form the next layer, one edge further out. After `k` steps, the layer we hold is the answer.

One rule keeps the count right: never enter a node twice. The set `seen` holds every node reached so far, and any link into it is skipped. In the picture below, watch the link from 5 back to 10. Without the set, the walk would step onto 10 again and count it as two edges away.

<figure data-figure="outward"></figure>

A walk that finishes one layer before it starts the next is called breadth-first search, or BFS. With parent links added, the tree is an undirected graph: every link can be followed both ways.

### Why it's correct

Say a layer holds exactly the nodes `d` edges away. Any node `d + 1` edges away is linked to one of them, so we reach it. A link can also lead to a node we have been to before, which is closer, and `seen` skips it. So the next layer holds exactly the nodes `d + 1` edges away.

Two slips break this. Without `seen`, the test `trap-walk-back` returns 3 three times beside the right answer, 8. Keeping every layer, not only the last, returns four extra nodes on `trap-within-k`.

### Cost

Writing down the parents visits each node once. The walk enters each node at most once and follows at most three links from it. The loop runs `k` times even when a layer is empty, so the time is O(n + k). Stopping at an empty layer would make it O(n). The parent map, `seen` and the layers take O(n) space.
