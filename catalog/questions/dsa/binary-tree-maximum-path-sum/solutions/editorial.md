## Every path has a highest node

Every path in a tree has one node closest to the root. Call it the top. At the top, the path can use both of its sides. Going up from any other node, a path can use only one side, because the other side would make it bend back on itself.

So each node does two jobs. For the answer, it scores the path that bends at it: its own value plus the best one-sided gain from each child. For its parent, it reports only the better of its two one-sided gains, plus its own value.

A gain is only worth taking when it is positive. A negative gain would lower the score, so it counts as zero, which means "do not go that way".

## Walk the tree from the bottom up

Collect the nodes with a stack so that every node appears before its children. Then go through that list in reverse, so each node is handled after its children.

Take the tree 1, -2, 3, which is a root with children -2 and 3. The leaves report -2 and 3. At the root, the gains are 0 from the -2 side (negative, so dropped) and 3 from the 3 side. The path that bends at the root scores 1 + 0 + 3 = 4, which is the answer, and the root reports 1 + 3 = 4 upward.

Each node is handled once, with a constant amount of work and one map lookup per child. So the time is O(n), and the stored gains take O(n) space.
