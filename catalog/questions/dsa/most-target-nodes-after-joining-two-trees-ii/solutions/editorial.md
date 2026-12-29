## Walk from every node

Every node `i` has a choice of `m` partners in the second tree, and each choice changes which nodes are an even number of edges away. Trying every pair looks like the only way.

Start with one tree. Walk out from `i`, note the number of steps to every node, and count the even ones. Node `i` counts too, at 0 steps. The picture below does this for each node of the first tree in the fourth example. Watch the table: two lists keep coming back.

<figure data-figure="own-tree"></figure>

Now join `i` to a node of the second tree, its partner. Every path from `i` into that tree crosses the new edge first. So each node there is one step further from `i` than from the partner. Odd distances from the partner become even distances from `i`.

The picture below tries each partner in turn.

<figure data-figure="other-tree"></figure>

Nothing here depends on where `i` sits. The best partner brings the same number of nodes to every `i`. So the answer is node `i`'s own count plus the best gain.

This is correct, because every node and every partner is tried. But it walks a whole tree from each of its nodes. That is O(n² + m²) time and O(n + m) space. With 100,000 nodes in each tree, it makes about 20 billion visits.

## Colour each tree, then count the groups

The walks kept finding the same two lists, because each step along an edge turns an even distance into an odd one. So the nodes of a tree fall into two groups. Every edge joins one group to the other. Two nodes are an even number of steps apart exactly when they share a group.

One walk is enough to find the groups. Put node 0 in group 0. Give its neighbours group 1, their other neighbours group 0, and so on outward, until every node has a group. Splitting a graph into two sides like this is called two-colouring, and the walk is a breadth-first search.

The picture below colours both trees and counts each group as it goes.

<figure data-figure="two-groups"></figure>

Now each half of the answer is one of these counts:

- **In the first tree,** the targets of `i` are its own group.
- **In the second tree,** the new edge is one more step. So `i` counts the group its partner is not in. Pick a partner in the smaller group, and the larger group counts.

Both groups always have a node to pick, because each tree has at least two nodes. The picture below adds the two counts for each `i`.

<figure data-figure="answers"></figure>

### Why it's correct

A path in a tree switches groups at every edge. After an even number of edges it is back in the group it started in. So the groups give exactly the even distances, and no walk from `i` is needed.

The usual slip is to join every node to node 0 of the second tree. On `trap-star-in-second`, node 0 is in the larger group, so joining it brings in only node 1. That gives 2 for each node, but the answer is 4.

### Cost

Each tree is walked once, and each edge is looked at from both ends. The answers take one addition each. That is O(n + m) time. The neighbour lists, the groups and the queue take O(n + m) space.
