## Flip each link as you walk

Each node points forward, and reversing means every node must point back. That wipes out the forward link, so save it first.

Walk the list once with two pointers. `previous` starts with nothing. For each node, save its old link, point the node back at `previous`, then move both pointers one step on.

The pictures below walk the first example, one pass at a time. The first shows the part already flipped. The second shows the part still to go.

<figure data-figure="flipped"></figure>

<figure data-figure="to-flip"></figure>

Each pass adds one node to the front of the flipped part and takes one off the front of the part still to go. When the second picture is empty, the first is the answer.

Why it's correct: the saved link is the only way to reach the rest of the list, so no node is lost. Each node is flipped once, and the last node flipped is the new front. So return `previous`.

The trap is returning the old head. The old head was flipped first, so it now ends the list and points to nothing.

Time is O(n), since each node is handled once. Space is O(1), since the walk keeps only `previous`, `current` and the saved link.
