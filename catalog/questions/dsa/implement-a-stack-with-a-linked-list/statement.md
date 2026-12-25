A stack gives back the value that was added last. Build one that stores its values in a singly linked list, where each node holds a value and a link to the next node.

Write a class `LinkedStack`:

- `LinkedStack()` starts empty.
- `push(val)` puts the integer `val` on the top of the stack. It returns nothing.
- `pop()` removes the top value. If the stack is empty, it does nothing. It returns nothing.
- `top()` returns the top value without removing it, or -1 if the stack is empty.
- `size()` returns how many values are in the stack.
- `is_empty()` returns true if the stack has no values, and false otherwise.

Every call must take constant time, however many values the stack holds. Values can repeat.

A test's first call makes the `LinkedStack`. Then it calls the methods in order and checks what each call returns. The picture below shows the calls of the first example.

<figure data-figure="question"></figure>

## Constraints

- `0 <= val <= 10^9` for every pushed value
- The number of calls after the constructor is at least 1 and at most `10^5`
