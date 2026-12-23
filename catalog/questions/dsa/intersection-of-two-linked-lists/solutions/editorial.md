## Remember the nodes of one list

The lists share every node from the join on, but from either head you can't see where that is. Two nodes can hold the same number and still be different nodes, so values don't help. We have to ask whether two nodes are the same node.

The simplest way is to remember. Put every node of list A into a set: the nodes themselves, not their values. Then walk list B from its head. The first node already in the set is the first shared node.

The picture below runs this on the first example. Watch the two nodes that hold a 2. B's 2 is not in the set, because the 2 in there is A's own node.

<figure data-figure="remember"></figure>

### Cost

Call the lengths `m` and `n`. Each list is walked at most once, and a set lookup takes constant time on average. That is O(m + n) time. The set holds every node of A, so it takes O(m) space. To use less, we need a way to find the join without remembering anything.

## Walk both lists, then switch heads

Put one pointer at each head and move both one node at a time. If they are ever on the same node, that is the join. The picture below tries it.

<figure data-figure="in-step"></figure>

It fails because B has one more node before the join than A. Pointer `b` is one move late, and it stays one move late.

So give both pointers the same distance to walk. When `a` runs off the end of A, send it to the head of B. When `b` runs off the end of B, send it to the head of A. Then `a` walks A and B, and `b` walks B and A: the same nodes in another order.

The picture below runs this. Compare the two rows under the lists. The join is in different columns on the first lap, and in the same column on the second.

<figure data-figure="switch"></figure>

Moving two positions along the lists like this is called two pointers.

### Why they meet at the join

Say A has `x` nodes of its own, B has `y`, and they share `s`. Pointer `a` passes `x + s` nodes, then the end, then `y` nodes, and arrives at the join. Pointer `b` passes `y + s` nodes, then the end, then `x` nodes. Both counts are `x + y + s` plus one move for the end, so they arrive together.

If `x` and `y` are equal, they meet even sooner, on the first lap. They can't meet before the join, because no node there is in both lists.

### When nothing is shared

The end does the job of the join. After both lists, the two pointers run off the end on the same move. Both are then empty, so they are equal and the loop stops.

<figure data-figure="apart"></figure>

This works only if a pointer really stands on the end for one move. If you switch as soon as the next link is empty, the pointers never both reach the end. On lists that share nothing, that loop never stops.

Comparing values breaks here too. On `trap-equal-values`, with lists 7, 3, 7, 3 and 3, 7, 3, it returns a node although nothing is shared.

### Cost

Each pointer walks each list at most once, so this is O(m + n) time. Only two pointers are kept, so it is O(1) space. No link is changed.
