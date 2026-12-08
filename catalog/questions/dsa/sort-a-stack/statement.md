A stack holds `N` integers. Sort it into descending order, so that the largest value is at the bottom and the smallest is on top. Reading the list from its first element to its last gives the values from largest to smallest.

Change the stack in place. The function returns nothing.

You may use only recursion and these four stack operations: `is_empty` checks whether the stack has no values, `push` adds a value on top, `pop` removes the top value, and `top` reads the top value without removing it. Loops of any kind, such as `while` or `for`, are not allowed. The tests check only the final stack, not which operations you used, so this rule is yours to keep.

The stack may contain duplicates, zeros, and negative values. The last element of the list is the top of the stack.

## Constraints

- `1 <= N <= 100`, the number of values in the stack
- `-10^9 <= stack[i] <= 10^9`
