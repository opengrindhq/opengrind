## Only the direct reports

Add the importance of the given employee and of each direct subordinate. This is simple, but it misses everyone who reports to a subordinate. It is right only when no subordinate has reports of their own.

## Index by id, then walk with a stack

Each employee has one leader, so the reports form a tree, and walking down from the given employee reaches each person in it exactly once. First put the employees in a map from id to employee, so any id is found at once. Then keep a stack of ids still to add. Pop an id, add that employee's importance to the total, and push each of their direct subordinates. Repeat until the stack is empty.

The walk uses an explicit stack, not recursive calls. A chain of two thousand managers would need two thousand nested calls, and Python's default limit is only a thousand nested calls. A stack held in a list has no such limit.

Take employee 4 in this list, `[[4, 2, [7]], [7, -1, [5, 6]], [5, 3, []], [6, 8, []]]`. The stack starts with 4 and the total is 0. Pop 4, add 2, and push 7. Pop 7, add -1, and push 5 and 6. Pop 6, add 8. Pop 5, add 3. The stack is empty, and the total is 12.

Building the map takes O(n) time and space. The walk visits each employee once, so the whole method is O(n) time and O(n) space.
