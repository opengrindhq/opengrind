## Pick the topmost value and split

The first value in the level order is the root. The trouble starts right after it. Level order moves across the whole tree, so the values of the left side and the right side come mixed together.

The inorder list never mixes the sides. It lists a node's whole left side, then the node, then its whole right side. So once we know the root, everything before it is one side and everything after it is the other.

Each side is now a piece of the inorder list, and we need its root. That root can be anywhere in the level order. But level order goes from the top down, so a node always comes before everything below it. So the root of a piece is the value in that piece with the smallest place in the level order.

A place here is a position in the level order. We store the place of every value in a map, a lookup table from value to place. Without it, comparing two values would mean searching the level order each time. Then one scan of a piece finds its root. Split the piece there and do the same on each side. A function that calls itself on both sides does this, and an empty piece means no child.

The picture below runs this on the fourth example. The inorder list goes across and the level order goes down, so each value sits at one crossing. A piece is a band of columns, shaded orange. Watch the topmost value inside each band. How large the number is plays no part.

<figure data-figure="bands"></figure>

The band of 6 and 1 shows the point. In the level order, 9 and 2 sit between them, but those belong to the other side. Inside the band, 1 comes first, so 1 is the root and 6 hangs below it.

### Why it is correct

The first piece is the whole tree. If a piece holds exactly one subtree, its root is above everything else in it, so the scan finds that root. Inorder then puts exactly the left side before it and exactly the right side after it. So both new pieces hold one whole subtree each, and the same argument works again.

### Why not take the next value

It is tempting to skip the scan and give each piece the next unused level-order value. That works for a preorder list, which finishes the left side before it starts the right. Level order doesn't.

The picture below runs that idea on inorder `[4, 2, 1, 3]` and level order `[1, 2, 3, 4]`. The value taken turns red when it is outside its band.

<figure data-figure="next-value"></figure>

The band holding only 4 is given 3, which belongs on the other side of the root. So 3 and 4 both end up in the wrong place. The value has to come from inside the piece.

### Cost

Building the map takes n steps. After that, each piece is scanned once. When the tree is a chain, each root leaves a piece only one value shorter. The scans then read n, then n − 1, then n − 2 values, about n²/2 in all. So the time is O(n²) in the worst case. For 500 values that is about 125,000 reads.

In a balanced tree, the pieces on one level add up to at most n values, and there are about log n levels. The time there is O(n log n).

The map holds n places. The calls go as deep as the tree is tall, which is n for a chain. So the space is O(n).
