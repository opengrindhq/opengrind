## Stack walk, then reverse

A postorder lists each node after everything below it. Flip the rule around: list each node before its children, and take the children from the right. That order is exactly the postorder read backwards, so one reverse at the end gives the answer.

The walk uses an explicit stack, not recursion. Start with the root on the stack. Pop a node, add its value to the output, and push its children in their stored order. The last child is pushed last, so it is popped first, which is the right-to-left order the flipped rule needs.

Take the first example, root `4` with children `8`, `9` and `2`; `8` has child `1`, and `2` has children `7` and `3`. The pops give `4`, `2`, `3`, `7`, `9`, `8`, `1`. Reversing that list gives `1, 8, 9, 7, 3, 2, 4`, the postorder.

Every node is pushed and popped once, so the time is O(n). The stack and the output each hold at most n values, so the space is O(n).
