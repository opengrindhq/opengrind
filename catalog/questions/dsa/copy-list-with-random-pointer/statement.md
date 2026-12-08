Each node in a linked list holds a value, a next link to the following node, and a random link. The random link may point at any node in the list, or at nothing.

Build a complete copy of the list. Every node in the copy must be new: no link in the copy may point at an original node. The copy's next links follow the same order as the original, and each copy's random link must point at the copy of the node that the original's random link points at. Return the head of the copy.

Values can repeat, so tell nodes apart by identity, not by value.

## Constraints

- The list has at most 1000 nodes, and it may be empty.
- Each value is between -10^4 and 10^4.
- Each random link is either empty or points at a node in the list.
