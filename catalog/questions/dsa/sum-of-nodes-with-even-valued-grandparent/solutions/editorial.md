## Search the tree for each node's parent

For each node, search the whole tree for its parent, then search again for the parent's parent. If that grandparent is even, add the node's value to the total.

This is correct, because each node has a well-defined grandparent. But each search walks the tree, and there is one pair of searches per node. With ten thousand nodes that is about a hundred million steps: O(n²) time.

## Walk down once, carrying the parent and grandparent values

Walk the tree from the root. Give each node two numbers: the value of its parent and the value of its grandparent. The root has neither, so give it a stand-in value of 1, which is odd and so never counts.

When a node is visited, its grandparent value is already known. Add its value if that is even. Then give its children new numbers: the node's own value becomes their parent value, and the node's old parent value becomes their grandparent value.

Walk through the second example, `[6, 4, 5, 8, null, null, 2]`. The root 6 gets the stand-ins (1, 1), so it does not count. Its children 4 and 5 get the parent value 6 and the grandparent value 1, so neither counts. The node 8 is a child of 4, so its grandparent value is 6, which is even: it counts. The node 2 is a child of 5, and it counts for the same reason. The total is 8 + 2 = 10.

Each node is visited once with constant work, so the time is O(n). The space is the depth of the tree, since a stack holds the nodes not yet visited. The walk is iterative, so a line of ten thousand nodes does not overflow the call stack.
