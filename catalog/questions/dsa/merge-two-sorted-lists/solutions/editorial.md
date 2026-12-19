## Collect the values and sort

Both lists are sorted, but their values can interleave. You can't put one whole list after the other.

The plain way ignores the order you were given. Walk the first list and write down every value, then do the same for the second. Sort the values, and build a new list from them, one new node for each value.

That is right, but it throws away what the question hands you. The lists were already sorted, and the sort does that work again. With m nodes in one list and n in the other, sorting takes O((m + n) log(m + n)) time. The values and the new nodes take O(m + n) extra space.

## One pass, re-linking the nodes

Look at the two front nodes. Each list is sorted, so every node behind a front is at least as big as that front. So the smallest value not yet placed is always one of the two fronts. Take the smaller one, and the question shrinks by one node.

The result is built by changing links, not by making nodes. Keep a spare node, `dummy`, in front of it, and a pointer `tail` on its last node. At each step, compare the fronts, link the smaller one after `tail`, and move both `tail` and that list's front on by one. With the spare in front, the first node is linked like every other, so the head needs no special case. The answer is the node after the spare, `dummy.next`.

The loop stops when one list runs out. What is left of the other list is already sorted. If the loop ran at all, its front lost the last comparison, so none of it is smaller than `tail`. So it is not walked node by node: one link from `tail` attaches all of it.

The picture below walks the first example. The top two rows are the lists as given, with a pointer on each front. The third row is the result, from `dummy` to `tail`, and it grows by one node a step. Watch the last step: `list2` runs out, and one link joins `tail` to the rest of `list1`. The bottom row is then the list returned.

<figure data-figure="splice"></figure>

This is the merge step of merge sort, done on links.

### Why it is right

Each step links the smallest node left, so the result comes out sorted. Every node is linked exactly once: by a step of the loop, or by the last link as part of the leftover. None is copied and none is lost.

When the fronts are equal, the code takes the one from `list1`. Either would do: equal values can sit in any order.

An empty list needs no extra code. On the hidden test `first-empty`, `list1` has no nodes, so the loop never runs. The last link joins the spare to all of `list2`, and `dummy.next` is its head.

### The traps

Attaching only `list1`'s rest, whichever list ran out, fails on `second-longer`. There `list1` holds 1 and `list2` holds 2 and 3. The loop links 1, `list1` runs out, and the code attaches nothing. 2 and 3 are lost. The last line must attach whichever list still has nodes.

Putting the list with the smaller head first and hanging the other whole list after it fails on `crossing-pairs`: 1 and 5 against 2 and 3. It gives 1, 5, 2, 3. The values interleave, so the fronts must be compared at every step.

Returning `dummy` instead of `dummy.next` puts the spare's 0 at the front of the answer.

### The cost

Each pass of the loop links one node, so it runs at most m + n times. The last link is one step. So the time is O(m + n). The nodes are moved, not copied: the extra space is the spare node and a pointer, O(1).
