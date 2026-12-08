You run a list of operations on three stacks, numbered 0, 1 and 2. All three stacks are meant to share one array that has at most as many slots as there are operations. The tests check only the returned list, not how you store the stacks.

Operation `i` works on stack `stack[i]`. If `value[i]` is -1, the operation is a pop: remove the top element of that stack and record it. Otherwise it is a push: put `value[i]` on top of that stack.

A pop on an empty stack changes nothing and records -1.

Return the recorded results of the pops, in the order the pops happen. Pushes record nothing.

## Constraints

- `0 <= stack.length <= 100000`, and `value` has the same length.
- Each `stack[i]` is 0, 1 or 2.
- Each `value[i]` is -1 (a pop) or a value from 0 to 100000.
