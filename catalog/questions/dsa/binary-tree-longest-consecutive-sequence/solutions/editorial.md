## Start a run at every node

Treat each node as a possible start. From that node, follow only the children that hold one more than the node above them, and measure how far the run goes. Keep the largest length over all the starts. Each start costs as much as the run it follows, so the total is about n times the height. With a tree of up to 30000 nodes this is fast in practice, so it is a fair first answer, but it does repeat work.

## Carry the run down the tree

Walk the tree once from the root and pass down the length of the run that ends at the current node. A child that is one more than its parent extends that run by one. Any other child starts a new run at one. Keep the largest length seen along the way. Every node is visited once, so the time is O(n), and the space is the height for the walk.

Take the tree `[3, 4, null, 5, null, 6]`. The root holds 3 with run 1. Its left child, 4, is one more, so its run is 2. Then 5 is one more than 4, so its run is 3. Then 6 is one more than 5, so its run is 4. The right side is empty, and the best length is 4.

Both approaches agree on every tree. Carrying the run is the one to write, because each node is only touched once.
