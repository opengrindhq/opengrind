## Flip each link as you walk

Every node points forward, and you need each one to point back. But a node's link is also your only way to reach the rest of the list.

The simplest plan copies the values into an array, then writes them back in reverse. It works, but it changes values instead of links. It also needs extra space for every node.

We can turn the links themselves around instead. Once a node's next node is saved, nothing else needs its old link. So we can point it backwards safely.

Keep two places in the list. `previous` is the front of the part already reversed, and starts as nothing. `current` is the first node still waiting, and starts at the head.

Each pass of the loop does four things, in this order:

1. Save the node after `current`, as `following`.
2. Point `current` back at `previous`.
3. Move `previous` onto `current`.
4. Move `current` onto `following`.

The picture below steps through the first example. The nodes stay where they are, and only the arrows change. Each pass turns one link. First, 5 loses its arrow, because it now points at nothing. Then -3 and 8 point back.

<figure data-figure="flip"></figure>

The order of the four steps matters. If you change the link before saving it, the rest of the list is lost.

It is correct because of what holds after every pass. Following links from `previous` visits the handled nodes in reverse. Following links from `current` visits the rest, untouched. When `current` runs out, every node has been handled.

So return `previous`, not `head`. The original head is now the last node, and its link points at nothing. Returning it gives a list of one node.

A list of 8, 1, 4 catches this: the answer starts at 4, but `head` still holds 8 alone.

The picture below shows the first example after the walk. No arrow leaves the node at `head`, while `previous` reaches every node.

<figure data-figure="old-head"></figure>

An empty list needs no special case. `current` starts as nothing, the loop never runs, and `previous` returns nothing.

Time is O(n), because each node is handled once. Space is O(1), because only three node references are kept, however long the list is.

You could also write this with recursion, one call per node. That adds a stack as deep as the list, so the loop is the safer choice.
