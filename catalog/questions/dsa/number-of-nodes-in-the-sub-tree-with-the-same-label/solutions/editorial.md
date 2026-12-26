## Search each subtree on its own

Every node asks its own question, about its own letter and its own part of the tree. The edges don't even say which way is down.

So first find out. Start at node 0 and walk outward, and note for each node the one we came from: its parent. Every other neighbour is then a child, one level below.

Now answer each node directly. Walk down through its children, their children and so on, never back up through a parent. Count the nodes whose letter matches the one you started from.

The picture below does this on the fourth example. Each row of the grid is one walk. Watch how often the same column is tinted again.

<figure data-figure="every-subtree"></figure>

This is correct, because each walk visits exactly one subtree. But a node is visited once for itself and once for every node above it. On a path of 100,000 nodes that adds up to about 5 billion visits. The time is O(n²) on a path, and the space is O(n).

## Fold letter counts up the tree once

The walks from high nodes repeat the walks from low ones. We would like a node to use what its children already found.

A child's answer alone isn't enough. It counts the child's letter, and the parent may carry a different one. The picture below shows what the root has to be told.

<figure data-figure="parts-below"></figure>

So let each node keep 26 counts, one for each letter. **A node's counts are its children's counts added together, plus one for its own letter.** Its answer is the count of its own letter.

A node can only finish once all its children have. The first walk from node 0 gives us that order. It reaches every parent before its children, so its list read backwards has every child before its parent.

At each node on the way back, do three things. Add its own letter, read its answer, then add all its counts to its parent's. In the picture below, watch the letter a reach node 0 through node 1, which is a b.

<figure data-figure="fold"></figure>

Handling the children before their parent is called a post-order traversal, a form of depth-first search.

### Why it's correct

Below a node, every other node lies in exactly one child's subtree. So adding the children's counts misses nothing and counts nothing twice. When a node's turn comes, all its children have already added theirs, so its answer is final.

### Near misses

**Passing up only the node's own letter.** In the third example, nodes 0 and 3 carry a, with a c and a b between them. If the b and the c pass up only their own letters, node 0 never hears of node 3 and answers 1, not 2.

**Going by node number.** A parent can have a larger number than its child. In the third example, node 4 is the parent of node 2. Counting down from the largest number sends node 4's counts up too early, and node 0 answers 1 again.

**Recursion.** A recursive function gives the same answers. But on a path of 100,000 nodes it nests 100,000 calls, which can run out of stack. The stored order avoids that.

### Cost

Each node adds 26 counts to its parent once. That is O(26 · n) time, which is linear in the number of nodes. The counts take O(26 · n) space, and the neighbour lists, parents and order take O(n).
