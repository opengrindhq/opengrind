## Write the nodes into two rows

It is easy to see which list each node belongs to. The care goes into the links: every node already points at a node of the other list.

The plainest plan is to leave the links alone at first. Walk the list and count places from 1. Store each node at an odd place in an array called `first`, and every other node in `second`. When the walk is over, link the nodes inside each array, in order.

The picture below runs this on the fourth example. Watch the two rows fill by turns.

<figure data-figure="rows"></figure>

The last node of each array must link to nothing. Its old link may still lead into the other list.

Each node is stored once and linked once, so this is O(n) time. The two arrays together hold every node, so it takes O(n) extra space. The list itself already holds the nodes, so can we do without the arrays?

## Relink alternate nodes

The nodes take turns: first list, second list, first list, second list. So the next node of the same list is always two links away, just past one node of the other list. We can reach it by following links, with nothing stored.

Keep one pointer on the last node of each list. `odd` starts on the first node and `even` on the second. Each pass of the loop writes two links:

1. `odd.next = even.next` links the first list past the node `even` is on. Then `odd` moves onto the node it now links to.
2. `even.next = odd.next` links the second list past the node `odd` is on. Then `even` moves on too.

Before the loop, save the two front nodes as `odd_head` and `even_head`. They are what we return.

The picture below draws the list in two rows. Watch the grey zigzag turn into two straight lists.

<figure data-figure="chains"></figure>

### Why it is correct

A link is overwritten only when `odd` or `even` is already on the node it led to, so no node is lost. Both lists take their nodes from front to back, so both keep the original order.

### When to stop

`even` is always ahead of `odd`, so it reaches the end first. The loop runs while `even` is a node with a node after it.

- With an even count, `even` stops on the last node, which already links to nothing. The last node of the first list still has its old link to it.
- With an odd count, the last pass links both lists to nothing, and `even` becomes nothing. Testing only `even.next` would crash here.

After the loop, set `odd.next` to nothing. The even count needs it, and the odd count isn't harmed. An empty list has no `odd`, so check that first. A list with one node gives that node and an empty second list.

### The trap

Leave out that last step and the lists stay joined. The picture below runs that mistake on the same example. Read the first list at each step.

<figure data-figure="uncut"></figure>

An odd count hides this mistake: the first example, with five nodes, still passes. So test an even count too, such as 1, 2, 3, 4.

### Cost

Each pass moves both pointers one node along their lists, so there are about n / 2 passes. That is O(n) time. The code keeps only four variables, so it uses O(1) extra space. This is a use of two pointers that relinks a list in place.
