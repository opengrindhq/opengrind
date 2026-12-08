## Count the nodes, then walk to the middle

Walk the list once to count its nodes. The middle is half the count from the head. For an even count the second middle node is at position count / 2, which is the one the question wants. So walk from the head for count // 2 steps and return the node you reach.

This is correct and easy to check. It reads the list twice, though, which is O(n) time and O(1) space. It is only one extra pass, so it is not wrong, just less direct.

## Fast and slow pointers

Put a slow pointer and a fast pointer on the head. Each round, the slow one moves one node and the fast one moves two. Stop when the fast one has no next node to step to, and return the slow one.

Take `4, 8, 15, 16, 23`. The slow pointer starts at 4 and the fast at 4. Round one: slow is at 8, fast at 15. Round two: slow is at 15, fast at 23. The fast pointer now has no next node, so stop. The answer is 15, with 16 and 23 after it.

Take `9, 2, 7, 7`. Round one: slow at 2, fast at 7. Round two: slow at 7, and fast has run off the end. The answer is the first 7, at the third position. The middle nodes are the 2 and that 7, and the question wants the second of them.

Each node is visited once, so the time is O(n), and the space is O(1).
