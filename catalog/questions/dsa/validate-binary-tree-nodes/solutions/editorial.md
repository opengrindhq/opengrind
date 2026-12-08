## Try every node as the root

Pick each node in turn as the root and walk down from it, keeping a set of the nodes seen. Stop the walk early if a node turns up twice. If one walk reaches all n nodes with no repeats, the answer is true. This is correct, because only a real root can reach every node without a repeat. But it runs a walk of up to n steps from each of the n starting nodes, so it takes O(n^2) time and O(n) space. A long chain of 10,000 nodes makes it do the most work.

## Count parents, then walk from the root

Every node except the root has exactly one parent, so count the parents of each node from both child lists. A node with two parents makes the answer false. There must be exactly one node with no parent, and that is the only possible root. Walk down from it and count the nodes you reach. A node with at most one parent can't be reached twice from the root, so a count of n means every node is in the tree. This takes O(n) time and O(n) space.

Walkthrough on example 1 (n = 5). Node 0 has no parent. Nodes 1 and 2 each have one parent, node 0. Nodes 3 and 4 each have one parent, node 2. The only node with no parent is node 0, so the walk starts there: 0, then 2, 4, 3, 1. That is 5 nodes, equal to n, so the answer is true.
