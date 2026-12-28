## Sum of values minus sum of child references

The root is easy to see in a drawing: it's at the top. But we only get a flat list, and the root's entry can be anywhere in it.

One fact sets the root apart. Every other node has a parent, so it is listed as a child. The root never is.

The direct way is to take each node and search the whole list for a parent that names it. With 10,000 nodes, each search reads about 30,000 numbers, so that is O(n²) work. A set is faster. Put every listed child in it, then return the node that isn't there. That takes one pass to build and one to check, but the set holds up to n - 1 values.

Can we do it without the set? Count how often each value appears, leaving out the counts of children. Every node appears once at its own entry. Every node except the root appears once more, in its parent's entry.

So add a value when it is a node, and take it away when it is a listed child. Each node that has a parent is added once and taken away once, which leaves nothing. The root is only added, so its value is what remains.

The picture below runs this on the first example. Watch the tree: green means added, and a cross means taken away. At the end, one node is green with no cross.

<figure data-figure="cancel"></figure>

The total goes below zero on the way. That is fine. It only means some children were taken away before their own entries were read. The order of adding and taking away never changes the final sum, so the order of the entries doesn't matter either.

### Reading the list

The list mixes two kinds of numbers: node values and counts. A count must never go into the total. It only says how long the entry is: `2 + count` numbers, so the next entry starts at `i + 2 + count`.

Moving on by 2 each time forgets the children and reads them as new entries. On the first example, that returns -10, but the answer is 1.

### A tempting shortcut

The root is at the top, so it may seem that it must have the most children. The picture below runs that idea on the test `most-children-trap`. The root has two children, but one of them has three.

<figure data-figure="most-children"></figure>

How many children a node has says nothing about whether it has a parent.

### Cost

Each number in the list is read at most once. The list has n values, n counts and n - 1 listed children, so this is O(n) time. Only the total and a few positions are kept, so the space is O(1).

The total stays small. The values are different and at most 10,000, so they add up to about 50 million at most, which fits in a 32-bit integer.
