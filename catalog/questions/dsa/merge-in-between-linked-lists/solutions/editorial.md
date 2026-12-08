## Walk to the gap and relink three pieces

Positions start at zero. Walk from the head to the node just before position `a`. Call that node `before`. From `before`, take `b - a + 2` steps to reach the node at position `b + 1`, the first node after the gap. Call that `after`. Nodes from position `a` through `b` are the gap, and they are dropped when `before` is linked forward.

Next, walk to the last node of `list2`. Link `before` to the head of `list2`, then link that last node to `after`. The removed nodes are no longer reachable from `list1`, so nothing else needs to change.

Take `list1 = [5, 8, 2, 7, 1, 9, 4]`, `a = 2`, `b = 3`, and `list2 = [30, 31]`. The node before the gap is at position 1, the value 8. Three steps from it reach position 4, the value 1, so `after` is the node holding 1. The last node of `list2` is 31. Linking 8 to 30, and 31 to 1, gives `[5, 8, 30, 31, 1, 9, 4]`.

The walks cover at most the length of `list1` and the length of `list2`, so time is O(b + m), where m is the length of `list2`. Only a few pointers are kept, so space is O(1).
