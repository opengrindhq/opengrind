## Remember the nodes of one list

Put every node of list A into a set, by identity. Then walk list B from its head. The first node of B that is already in the set is the first shared node. Each node is seen once, so this takes O(m + n) time and O(m) space.

It is simple and easy to check. The set is the cost: it holds a record for every node of A.

## Walk both lists, then switch heads

Start one pointer at the head of A and another at the head of B. Move each pointer one node at a time. When a pointer reaches the end of its list, send it to the head of the other list. Stop when the two pointers are on the same node. If the lists share no node, both pointers reach the end at the same moment, and the answer is nothing.

Why does this work? Each pointer walks its own list and then the other one, so each covers m + n nodes in total. Both reach the shared part after the same count, so they meet there. The difference in length between the two lists is cancelled out. This takes O(m + n) time and O(1) space.

## A walk-through

Take list A as 2, 5, 9, 3, and list B as 6, 2, then the node 5 of list A. The pointers move like this:

| Move | Pointer in A | Pointer in B |
|---|---|---|
| 0 | 2 | 6 |
| 1 | 5 | 2 |
| 2 | 9 | 5 |
| 3 | 3 | 9 |
| 4 | end | 3 |
| 5 | 6 (switched to B) | end |
| 6 | 2 (B's second node) | 2 (A's first node) |
| 7 | 5 | 5 |

Both pointers stop on the 5 at move 7. The two 2s at move 6 are different nodes, which is why the walk compares nodes and not values.
