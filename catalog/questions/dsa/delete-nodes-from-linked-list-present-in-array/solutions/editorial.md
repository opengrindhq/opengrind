## Keep a set of values and relink around removed nodes

Checking each node against all of `nums` is slow when both are long. Put the values of `nums` in a hash set first. Then each check takes constant time.

Walk the list with one pointer. Keep a second pointer, `tail`, at the last node that stays. When the current node's value is in the set, point `tail` past it, so the node drops out of the list. Otherwise the node stays, and it becomes the new `tail`.

A dummy node sits in front of the head. It is never removed, so when the head itself must go, `tail` simply points past it and the dummy's next pointer moves on. The answer is the dummy's next node, which works whether or not the head was removed.

On the first example, `nums = [4, 9]` and `head = [4, 1, 9, 2, 4, 7]`:

| Node | In the set? | Action |
|---|---|---|
| 4 | yes | removed; tail stays at the dummy |
| 1 | no | kept; tail is now 1 |
| 9 | yes | removed; tail stays at 1 |
| 2 | no | kept; tail is now 2 |
| 4 | yes | removed; tail stays at 2 |
| 7 | no | kept |

The list left is `[1, 2, 7]`.

The walk visits each list node once, and each check takes constant time, so the time is O(n + m), where n is the number of nodes and m the length of `nums`. The set takes O(m) space.
