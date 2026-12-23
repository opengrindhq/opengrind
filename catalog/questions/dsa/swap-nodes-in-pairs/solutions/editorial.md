## Relink each pair in place

Swapping two nodes sounds like one change. In a linked list it touches three links, and one of them belongs to a node outside the pair.

One way around that is to put the nodes in an array, swap neighbours by position, and link them all again. That is O(n) time, but also O(n) space for the array. The list already holds every node in order, so we can change the links as we walk it.

Only one thing has to be remembered between pairs: the node just before the next pair. Call it `front`. Its link is the way into the pair, so it must end up leading to the pair's new first node.

The first pair has no node before it. So put a placeholder, often called a dummy node, in front of the head. Now every pair is handled the same way.

The picture below walks the first example, one pair a pass. Watch where `front` goes after each swap, and what happens to the last node.

<figure data-figure="pairs"></figure>

### Swapping one pair

Name the two nodes `first` and `second`. Then write three links, in this order:

1. `first` leads to the node after the pair.
2. `second` leads to `first`.
3. `front` leads to `second`.

The order of the first two matters. At the start, only `second` leads to the rest of the list. So `first` must copy that link before `second` turns back. Turn `second` back too early and the rest of the list is lost.

The picture below writes these links one at a time. The first node of each pair is above, the second below. Look at the row under them too: `second` drops out of it, and comes back when `front` is linked to it.

<figure data-figure="links"></figure>

### Why it is correct

After every pass, the list up to `front` is finished, and everything after it is untouched. One pass swaps the next two nodes and joins them on both sides, so this stays true.

The loop runs only while two nodes come after `front`. A single node at the end is never touched, and the pair before it already leads to it. An empty list or a list of one node skips the loop and comes back unchanged.

Return the placeholder's next node. `head` still names the old first node, which is now second.

### Where front goes next

`front` must move to `first`. It sounds wrong, but after the swap `first` is the last node of its pair, so it is the one just before the next pair.

Moving `front` to `second` is the common slip. The picture below makes it on the same list. Watch the red node.

<figure data-figure="wrong-front"></figure>

### Cost

Each pass moves two nodes along and writes three links, so the whole walk is O(n) time. It keeps a placeholder and three names, whatever the length of the list. That is O(1) space.

Recursion works too: swap the first pair, and let `first` lead to the result for the rest. It makes one nested call per pair, so it takes O(n) space on the call stack.
