You're given two singly linked lists, `list1` and `list2`, and two positions, `a` and `b`. Positions count the nodes of `list1` from 0, starting at its head.

Remove the nodes of `list1` from position `a` through position `b`, both included. Put all of `list2` in their place, in its original order. The nodes of `list1` after position `b` follow the end of `list2`, still in order.

Return the head of the resulting list. You may change both lists in place.

<figure data-figure="question"></figure>

## Constraints

- `3 <= list1.length <= 10^4`
- `1 <= a <= b < list1.length - 1`, so the first and last nodes of `list1` always stay.
- `1 <= list2.length <= 10^4`
- Every value is an integer that fits in a 32-bit signed integer. Values may repeat.
