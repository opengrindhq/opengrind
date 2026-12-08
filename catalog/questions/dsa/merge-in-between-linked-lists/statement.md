You're given two singly linked lists, `list1` and `list2`. Positions are counted from 0 at the head of `list1`.

Remove the nodes of `list1` from position `a` through position `b`, both included. Put all of `list2` in their place, in its original order, so that the node before the gap links to the start of `list2` and the end of `list2` links to the node that followed the gap. Nodes after position `b` stay in order.

Return the head of the resulting list. You may change `list1` in place.

## Constraints

- `3 <= list1.length <= 10^4`
- `1 <= a <= b < list1.length - 1`
- `1 <= list2.length <= 10^4`
- Every value is an integer that fits in a 32-bit signed integer.
