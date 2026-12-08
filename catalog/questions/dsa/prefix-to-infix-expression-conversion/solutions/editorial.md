## Read from the right

In a prefix expression every operator comes before its operands. Read the string from its end, and each operator then meets its operands already finished. Keep finished pieces on a stack. A letter becomes a piece on its own. When an operator comes up, pop two pieces. The first one popped is the left operand, and the second is the right operand. Join them with the operator inside parentheses, and push that piece back.

Here is a walkthrough on `*+pq-mn`. The stack is shown top first.

| Read | Stack after the step |
|---|---|
| n | [n] |
| m | [m, n] |
| - | [(m-n)] |
| q | [q, (m-n)] |
| p | [p, q, (m-n)] |
| + | [(p+q), (m-n)] |
| * | [((p+q)*(m-n))] |

The `-` pops m, then n, and pushes `(m-n)`. The `+` pops p, then q. The last `*` pops `(p+q)` as its left operand and `(m-n)` as its right, so the answer is `((p+q)*(m-n))`.

The code keeps each piece as a small tree, then writes the finished tree out in one pass with an explicit list, so long chains are safe.

Time is O(n): each character is handled once, and writing out visits each node once. Space is O(n) for the stack and the tree.

Swapping the two pops writes `(q/p)` for `/pq`. The `swap-trap` test catches that.
