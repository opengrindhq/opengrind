## Build each path as a string

Walk the tree with a stack. Each entry holds a node and the digits of the path down to it. A child's digits are the parent's digits plus the child's digit, so the string grows as you go down. At a leaf, the string is one path, and converting it to an integer drops any leading zeros. Add the value to the total. This is simple and correct, but it copies a string per node. For a tree with n nodes and height h that costs O(n * h) time, which is fine for at most 1000 nodes but wasteful.

## Carry the number down the tree

The number for a path is always the parent's number times ten, plus the node's digit. So carry the number itself instead of the string. Each stack entry holds a node and its number. Push the children with their numbers, and at each leaf add the number to the total. Each node is handled once, and there is no string to build: O(n) time, O(n) space for the stack.

Using an explicit stack rather than recursion matters here. A chain of 1000 nodes goes 1000 levels deep, and a recursive walk can run past a language's call-depth limit.

On the first example, `[5, 1, 4, null, 2]`, the stack goes like this:

| Node | Number on arrival | Action |
|---|---|---|
| 5 (root) | 5 | push 4 with 54, push 1 with 51 |
| 1 | 51 | push 2 with 512 |
| 2 (leaf) | 512 | add 512 |
| 4 (leaf) | 54 | add 54 |

The total is 512 + 54 = 566.
