## Read the list once, keeping each parent

The list gives every child, but a node doesn't point back up. So read it once from the front. Keep the root in a queue. For each node you take off the queue, the next unread pair of entries in the list (a pointer moves forward by two each time) holds its left and right children. Skip the -1 entries. Every real child gets a record of its parent: the node whose pair it came from.

Each node's record is written once, so after the pass the parent of every value is known.

## Walk up from x, then reverse

Start at x and follow the parent records, adding each value to a list, until you pass the root. The root has no parent, so the walk stops there. The list now runs from x up to the root. Reverse it, and you have the path from the root down to x.

## Walk-through

On `levels = [8, 3, 10, 1, 6, -1, 14, -1, -1, 4, 7, -1, -1, -1, -1, -1, -1]` and x = 7:

- Take off 8. Its pair is 3 and 10, so the parent of 3 is 8 and the parent of 10 is 8.
- Take off 3. Its pair is 1 and 6, so the parent of 1 is 3 and the parent of 6 is 3.
- Take off 10. Its pair is -1 and 14, so the parent of 14 is 10.
- Take off 1 and see two -1 entries. Take off 6. Its pair is 4 and 7, so the parent of 4 is 6 and the parent of 7 is 6.
- Nodes 14, 4 and 7 have only -1 children, so the pass ends.

Walk up from 7: 7, 6, 3, 8. Reverse it: 8, 3, 6, 7.

Complexity: one pass over the list and one walk up. Time is O(n) and space is O(n) for the parent records, where n is the number of nodes.
