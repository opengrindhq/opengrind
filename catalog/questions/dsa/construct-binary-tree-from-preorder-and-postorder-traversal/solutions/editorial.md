## Split the lists around the left root

The root is easy to find: it is first in preorder and last in postorder. The hard part is the rest. Neither list says where the left side stops and the right side starts.

Look at the value just after the root in preorder. Preorder goes to the left side next, and that side starts with its own root. Call this value the left root.

Now find the left root in postorder. There, a side ends with its own root. So the left side is everything up to and including that value. Count those values, cut both lists after that many, and the rest is the right side.

Each side is now the same question on shorter lists, so a function can call itself on each one. A piece with one value is a leaf. An empty piece means no child.

The picture below runs this on the first example. Watch the orange value: it opens the left side in one list and closes it in the other.

<figure data-figure="pieces"></figure>

### When there is only one child

A node with one child has no sure left or right. Hang the child on either side, and both lists come out the same. So taking the next value as the left root is always safe. If it is the only child, its side ends just before the root in postorder, and the right side comes out empty.

This is why the question accepts any tree that fits. The second example, `[1, 2]` and `[2, 1]`, has two answers.

### Cost

Every piece searches its postorder list and copies both lists. On a chain, where each node has one child, the pieces hold n values, then n − 1, then n − 2. That adds up to about n²/2, so the time is O(n²). The copies on a chain are all held at once, so the space is O(n²) too.

## Look up positions in a map

Both wastes can go. The search always asks where a value sits in postorder, and that never changes. So store every value's position in a map once, before building.

The copies can go too. A piece is always an unbroken run of values in each list. Three numbers describe it: where it starts in preorder, where it starts in postorder, and its size.

The left size now needs one sum. The map gives the left root's position in the whole list, so take away where this piece starts. Then add one, because the left root itself counts.

The picture below makes the same cuts on the same example. Watch the piece with root 8. It starts at position 2 in postorder, so the start matters in the sum.

<figure data-figure="ranges"></figure>

The left piece starts one place after the root in preorder, and at the same place in postorder. The right piece starts `left_size` places further on in both lists.

### Why it is correct

Each cut gives every side its own values, in both lists. The left piece is built to match its part of the lists, and so is the right. Put the root before them in preorder and after them in postorder, and the whole lists match.

Two slips break the sum. Leaving out the `+ 1` counts the left side without its own root. On the `full-three` test, that makes the left side empty and hangs 1 on the right. Forgetting to take away the start works while a piece starts at 0, then fails on the first right side with something below it.

### Cost

Filling the map takes one pass. After that each node does one lookup and a few sums, so the time is O(n). The map holds n positions. The calls go as deep as the tree is tall, at most n, so the space is O(n).
