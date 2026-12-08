## Read left to right with a stack of open nodes

Every number in the string is a node, and it is the child of the innermost node whose parentheses are still open. So keep a stack of open nodes. Beside each one, keep how many of its child slots are used.

Read the string from the left:

- A number makes a node. Attach it to the top of the stack in the first free slot, the left one if it is free and the right one otherwise. Then push it.
- An opening parenthesis changes nothing, unless it is followed at once by a closing one. An empty pair uses up the next child slot without adding a node.
- A closing parenthesis means that node and its children are finished, so pop the top.

The first number read is the root. A minus sign is read as part of the number that follows it.

On `8(3)(10)`: 8 is the root and goes on the stack. 3 is attached as the left child of 8 and goes on top. The closing parenthesis pops 3. Then 10 is attached as the right child of 8, since its left slot is used. The tree is 8 with children 3 and 10.

Each character is read once, and each node is pushed and popped once. The time is O(n) and the space is O(n) for the stack and the nodes.
