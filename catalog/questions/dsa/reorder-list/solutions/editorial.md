## Walk to the tail each time

The answer takes nodes from both ends. The front is easy to reach from `head`. The back is not, because a node knows only the node after it.

The plainest plan places one back node at a time. Start with `node` on the head. Walk `prev` to the node just before the end, cut the last node off there, and link it in after `node`. Then move `node` past it, and repeat until `node` has nothing after it.

In the picture below, watch the grey nodes: each pass walks most of the list again to find its end.

<figure data-figure="walk"></figure>

Each splice is quick, but each walk is up to n steps, one walk for every two nodes. That is O(n²) time and O(1) space: hundreds of millions of steps for 50,000 nodes.

## Collect the nodes, then relink

A list can't jump to its end; an array can. Put every node in an array, `nodes`, in order. Now the answer is the two ends taken in turn: `i` from the front, `j` from the back.

Each pass links `nodes[i]` to `nodes[j]` and moves `i` in. Then it links `nodes[j]` to the new `nodes[i]` and moves `j` in. When `i` meets `j`, that node comes last, so its link is set to nothing. With an even count, they meet halfway through a pass, and the loop stops there.

<figure data-figure="ends"></figure>

This is O(n) time, but the array costs O(n) extra space. The question asks for constant space.

## Split, reverse the back half, weave

In the first example's answer, 7, 8, 5, 6, 9, the front nodes come in their own order. The back nodes come last one first. So if the back half were reversed, the answer would alternate between two lists. Reversing needs only links, no extra memory.

So there are three steps, each one walk.

**1. Find the middle.** `slow` follows one link a pass and `fast` two. The loop stops when `fast`, or the node after it, is nothing. `fast` has gone twice as far, so `slow` is halfway. This is known as fast and slow pointers.

<figure data-figure="middle"></figure>

Counting from 0, `slow` stops on node n / 2, rounded down. With an odd count that is the middle node, and the front half keeps it. With an even count, `fast` runs off the end and `slow` stops on the second middle node: 9 in `four-nodes`, 7, 3, 9, 2. The front half is then two longer than the back, which is right: the answer, 7, 2, 3, 9, ends with two front nodes in order.

**2. Cut, then reverse the back half.** Set `slow.next` to nothing, so the front half ends at the middle. Then reverse the back half: save the next node, turn the link, step on.

<figure data-figure="reverse"></figure>

**3. Weave.** `first` walks the front half, and `second` the reversed back half. Each pass saves both next nodes, links `first` to `second`, and links `second` to the node `first` pointed at before. The loop stops when the back half runs out; the rest of the front half is already in order.

<figure data-figure="weave"></figure>

### Why it is correct

The answer alternates a front node with a back node counted from the end. Reversed, the back half lists exactly those: the last node, then the second-last, and so on. The front half is never shorter, so `first` always has a node while `second` does.

### Two traps

Skip the reverse, and the weave pairs the front with the back half in its given order. The picture below runs that on the hidden test `even-count`, 8, 7, 6, 5, 4, 3. The node after 8 should be the last node, 3, but it comes out as 4.

<figure data-figure="forwards"></figure>

Forget the cut, and the middle node still links to the back half's first node. The weave links that node back toward the middle, so a walk from `head` goes round in a loop and never ends. The hidden test `odd-count` catches it.

### Cost

Each step walks the list at most once, so the time is O(n). A few pointers are all it keeps: O(1) extra space.
