## Level by level, filing each value under its column

Finding a node's column is easy. The root is in column 0, a left child is one less than its parent, and a right child is one more. The hard part is the order inside a column, because its nodes can hang from different branches.

### A first try: depth first

Walk the tree, carry each node's column along, and add each value to the end of its column's list. The simplest walk is depth first: the whole left side, then the right.

The picture below tries it on the last example. Watch column 1.

<figure data-figure="depth-first"></figure>

The walk met the 3 before the 7, though the 7 is two rows higher. A depth-first walk goes to the bottom of one branch before it looks at the next.

We could repair this. Store each node's row beside its value, then sort every column's list by row. That works, but a better walk needs no sort inside a column.

### Visit the higher nodes first

A column is read from the top down, and from left to right inside a row. So visit the whole tree in that order: row by row, each row left to right. Then every value belongs at the end of its list.

This walk is called breadth-first search, or level-order traversal. It keeps a queue, a line where nodes leave at the front and join at the back. Each entry holds a node and its column. Take the front entry, add its value to its column's list, then queue its left child and its right child.

The picture below runs it on the same tree. Watch the 7 get in before the 3 this time.

<figure data-figure="level-order"></figure>

At the end, sort the column numbers and return their lists in that order. The sort is needed because the root's column is found first, but it is rarely the leftmost.

### Why it is correct

Children join behind every node already waiting. So a whole row leaves the queue before the next one starts, and a higher node is always filed first.

Inside a row, nodes leave from left to right. Their children join in that same order, left child before right child, so the next row is also in order. That settles the tie when two nodes share a row and a column.

Queueing the right child first breaks this. On `[1, 2, 3, null, 4, 5, null]`, the 4 and the 5 share a spot in column 0. The answer there is `[1, 4, 5]`, but that slip returns `[1, 5, 4]`.

### Cost

Each of the `n` nodes joins and leaves the queue once, so the walk takes O(n) steps. Putting the column numbers in order costs the rest. A chain that leans one way has `n` columns, so the total is O(n log n) time at worst. The queue and the lists hold each node once, which is O(n) space.
