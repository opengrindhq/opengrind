## Walk down with the two ancestors

Every node at depth two or more is the last node of exactly one triplet. Its parent and grandparent are the two nodes above it. So the answer is the number of such nodes whose sum with those two values is strictly above x.

Walk the tree once, from the root down. Each stack entry holds a node, its depth, and the values of its parent and grandparent. When you pop a node at depth two or more, add its value to the two carried values and compare the sum with x. Then push its children, passing this node's value down as their parent value, and the carried parent value down as their grandparent value.

The walk visits every node once, so it takes O(n) time. The stack holds only the nodes waiting on the way down, so the space is O(h), where h is the height of the tree. For a chain that is O(n).

Searching for each node's ancestors from the root instead would cost O(n) per node, which is O(n squared) on a chain. The single walk avoids that.

Walkthrough on the first example: the tree 5, 2, 8, 1, 4, null, 9 with x = 10. The nodes at depth two are 1, 4 and 9.

- Node 1 under 2 under 5: 5 + 2 + 1 = 8. Not above 10.
- Node 4 under 2 under 5: 5 + 2 + 4 = 11. Count it.
- Node 9 under 8 under 5: 5 + 8 + 9 = 22. Count it.

The answer is 2.
