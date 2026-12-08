## Collect, reverse the slice, rebuild

Walk the list once and write its values into an array. Reverse the part of the array from position left to position right, then build a new list from the array. This is easy to get right, and it is O(n) time. But it builds a second list, so it uses O(n) space, and the nodes can be rearranged in place with no second list at all.

## Splice each node to the front of the range

Put a dummy node in front of the head, so that a change at position 1 works like any other change. Walk to the node just before position left, and call the first node of the range `current`. Now repeat right minus left times: take the node right after `current`, and move it to just after the node before the range. Each lift puts one more node at the front, and `current` never moves. After the last lift, the range is reversed.

Take the first example, `head = [10, 20, 30]` with `left = 1` and `right = 3`. The dummy node is before 10, and `current` is 10.

| Lift | Node moved | List after the lift |
|---|---|---|
| 1 | 20 | 20, 10, 30 |
| 2 | 30 | 30, 20, 10 |

Each node is moved once, and the walk to position left is one more pass at most. The total is O(n) time and O(1) extra space.
