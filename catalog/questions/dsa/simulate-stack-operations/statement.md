You are given the contents of a stack as a list of integers, listed from top to bottom, and a list of operations to apply in order. Each operation is one of these:

- `pop` removes the top element and records its value.
- `peek` looks at the top element without removing it. It records nothing.
- `push x` puts the integer `x` on top of the stack.

Return the recorded values from the `pop` operations, in the order they happened.

## Constraints

- `0 <= elements.length <= 10^5`
- `1 <= operations.length <= 10^5`
- `-10^4 <= elements[i] <= 10^4`
- Each `push` has one integer `x` with `-10^4 <= x <= 10^4`, written as `push x` with one space.
- Every `pop` and `peek` runs on a non-empty stack.
