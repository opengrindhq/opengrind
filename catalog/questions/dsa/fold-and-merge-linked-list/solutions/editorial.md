## Reverse the first half and pair

The first pair to multiply sits in the middle of the list, on both sides of the fold. From there, the second half is read forward and the first half backward. But a linked list has no links that lead back.

### The slow way

Count the nodes, so we know where each half ends. For each node of the second half, walk from the head to the node that lands on it.

That is correct, but the walks repeat each other. With 100,000 nodes there are 50,000 pairs. Their walks add up to about 1.25 billion steps. That is O(n²) time.

### Turn the links round

The order is only wrong in the first half. If its links pointed the other way, its last node would come first, and both halves could be read forward.

So we turn them, in place. This is reversing a linked list, stopped halfway. Each pass does three things:

1. Save the next node in `nxt`.
2. Point the current node, `cur`, back at `prev`, the node before it.
3. Move `prev` and `cur` one node on.

After `half` passes we stop. The picture below does this on the first example. Watch where `prev` and `cur` end up.

<figure data-figure="turn"></figure>

They stop on 4 and 2, one on each side of the fold. That is the first pair, and nothing had to be searched for.

### Multiply pair by pair

Put `first` on `prev` and `second` on `cur`. Multiply the two values, add a node with the product to the new list, and move both one link on.

The new list starts with a placeholder node, `dummy`. With it, the first product is added in the same way as every other. At the end we return the list that starts after it.

<figure data-figure="pairs"></figure>

The products come out as 8, 3 and 35. That is the order of the second half, as the question asks.

### Why it is right

`first` and `second` start on the two nodes beside the fold, and those two land together. Each move takes both one node further from the fold, so they always land together. The halves are equally long, so both run out at the same moment and no node is left over.

### The traps

**Pairing without turning.** Walking both halves from their front nodes looks natural. The picture below tries it on the list 11, 6, 4, 9.

<figure data-figure="same-order"></figure>

It gives 44 and 54, but the answer is 24 and 99.

**Looking for the second half too late.** Once the links are turned, the head is the end of the first half. A walk from it finds nothing. So keep `cur`: it is the only way left into the second half.

**Turning the second half.** This gives the right pairs in the wrong order. The first example comes out as 35, 3, 8.

### The cost

One pass counts the nodes, one turns half of them, and one multiplies the pairs. Each takes at most n steps, so this is O(n) time.

Turning the links needs only a few variables. So the extra space is O(1), not counting the n / 2 nodes of the answer. The input list is changed, though. If the caller still needs it, turn the first half back at the end.
