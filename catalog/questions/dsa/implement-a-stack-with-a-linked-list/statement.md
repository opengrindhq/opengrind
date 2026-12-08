Build a stack of non-negative integers. You must store the values in a singly linked list, and every operation must take constant time. The class is named `LinkedStack`, and it starts out empty.

It has these operations:

- `push(val)` puts `val` on the top of the stack. It returns nothing.
- `pop()` removes the top value. If the stack is empty, it does nothing. It returns nothing.
- `top()` returns the top value, or -1 if the stack is empty.
- `size()` returns how many values are in the stack.
- `is_empty()` returns true if the stack has no values, and false otherwise.

## Constraints

- `0 <= val <= 10^9` for every pushed value
- The number of calls after the constructor is at least 1 and at most `10^5`
