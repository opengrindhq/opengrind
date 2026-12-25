## Splice each node into the ordered part

In an array, putting a value in the middle means shifting everything after it. In a linked list nothing shifts, but you can't jump to the middle either. You have to walk there, and a careless link loses the rest of the list.

So keep a second chain whose values always go up: the ordered part. It starts empty. Take the nodes in list order and put each one where it belongs in that chain. When the list is used up, the chain is the answer. This is insertion sort, the way many people sort a hand of cards.

The picture below runs it on the fourth example. Watch where each node lands: in an empty chain, at the end, at the front, and between two others.

<figure data-figure="grow"></figure>

### Find the place

Walk along the ordered part while the next value is smaller than the new one. Stop at the first value that isn't. The values only go up, so nothing further on can be smaller either. The new node goes right there.

To link a node in, you need the node before the place. The front of the chain has none. So put a dummy node ahead of the chain: a placeholder whose value is never read. Now every place has a node before it, and the front needs no code of its own.

In the picture below, `prev` is the node before the place, and box 0 is the dummy. Orange marks the value being compared.

<figure data-figure="walk"></figure>

The walk looks at the node after `prev`, not at `prev` itself. When that node is missing, the new value is the largest so far and goes at the end. A walk that stops one node early gets `[1, 2, 3]` wrong: it returns `[2, 3, 1]`.

### Write the links

The next picture draws the same run with every box in one spot, in order of value. Only the arrows change, and each node costs two links.

<figure data-figure="links"></figure>

The order of the writes matters twice:

- **Save the next node first.** The node being placed holds the only link to the nodes still waiting. Rewriting it would lose them all.
- **Write the new node's link before `prev`'s.** `prev` holds the only link to the rest of the ordered part, so copy it before you change it.

### Why it's correct

After every step the ordered part goes up. The new node follows only smaller values, and every value after it is at least as large. So once all the nodes are placed, the whole list is in order. An equal value stops the walk too, so the new node lands in front of it. Equal values look the same, so the output doesn't change.

### Cost

Each node may walk past every node already placed, so this is O(n²) time in the worst case. That worst case is a list already in ascending order, because every walk goes to the end. With 5,000 nodes that is about 12.5 million comparisons, which is fine here. A list in descending order is the fastest: every walk stops at its first comparison.

The extra space is the dummy node and three variables, so O(1). For much longer lists, merge sort takes O(n log n) time and also only changes links.
