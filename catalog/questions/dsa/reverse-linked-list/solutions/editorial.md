## Flip each link as you walk

Every node points forward, and you need each one to point back. But a node's link is also your only way to reach the rest of the list.

The simplest plan copies the values into an array, then writes them back in reverse. It works, but it changes values instead of links. It also needs extra space for every node.

We can turn the links themselves around instead. The danger is in the order. Turn the first link straight away, and nothing leads to the second node any more.

So save the next node first, under a name of its own. After that, the old link isn't needed, and turning it is safe. The picture below shows both orders on the first example.

<figure data-figure="save-first"></figure>

Now do that for every node. Keep two places in the list. `previous` is the front of the part already reversed, and starts as nothing. `current` is the first node still waiting, and starts at the head.

Each pass of the loop does four things, in this order:

1. Save the node after `current`, as `following`.
2. Point `current` back at `previous`.
3. Move `previous` onto `current`.
4. Move `current` onto `following`.

The picture below walks the first example. Each pass takes three steps: save, turn the link, then move both names on. The nodes stay where they are. A turned link is green.

Watch the list underneath. It is what you get by following links from `previous`. Each pass puts one more node at its front, so it grows in reverse.

<figure data-figure="flip"></figure>

### Why it is correct

After every pass, two things hold. Following links from `previous` visits the handled nodes in reverse. Following links from `current` visits the rest, untouched.

When `current` runs out, every node has been handled. So the list from `previous` is the whole list reversed.

### Return previous, not head

`head` never moves. It still names the old first node, which is now the last one, and its link points at nothing. Returning it gives a list of one node.

The picture below walks the first example again, and reads the list from `head` after each pass. One pass is enough to lose the rest: from then on, `head` leads to 5 alone. The answer starts at 8, where `previous` ends up.

<figure data-figure="old-head"></figure>

A list of 8, 1, 4 catches the mistake too: the answer starts at 4, but `head` still holds 8 alone.

An empty list needs no special case. `current` starts as nothing, the loop never runs, and `previous` returns nothing.

### Cost

Time is O(n), because each node is handled once. Space is O(1), because only three node references are kept, however long the list is.

You could also write this with recursion, one call per node. That adds a stack as deep as the list, so the loop is the safer choice.
