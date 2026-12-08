## Search from the source with three marks

Build a list of roads out of each node. Then search depth first from the source. Each node gets one of three marks: not yet seen, on the walk being explored, or finished. A finished node means every walk from it ends at the destination.

When the search looks at a road from the node it is on, one of four things happens:

- The road goes to a node on the walk. Some walk loops forever, so the answer is false.
- The road goes to a finished node. Nothing new to check, so skip it.
- The road goes to a node with no roads out, and that node is not the destination. A walk stops there, so the answer is false.
- Otherwise the search goes on into that node.

Before the search, two quick checks finish the job. If the destination has a road out, a walk that reaches it must keep going, so the answer is false. If the source has no road out, the only walk is the one that stays at the source, so the answer is true exactly when the source is the destination.

On the first example, `n = 5` with roads `[0,1]`, `[1,4]`, `[0,2]`, `[2,4]`, `[3,4]`, and source 0, destination 4: node 4 has no road out, so it is safe. The search goes 0, then 1, then 4, which is safe, so 1 finishes. Back at 0, it tries 2, which leads to 4, so 2 finishes too. Node 0 finishes, and the answer is true. Node 3 is never reached.

Each node is marked finished at most once, and each road is looked at once, so the time is O(n + edges) and the space is O(n + edges). The search keeps its own stack, so a chain of ten thousand nodes does not overflow the call stack.
