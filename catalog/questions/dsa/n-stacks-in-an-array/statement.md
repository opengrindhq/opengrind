Design a data structure that holds `N` stacks inside one array with `S` slots. The stacks are numbered 0 to N-1, and all of them share the same slots. A stack may grow into any free slot, including one that another stack has never used.

Build a class named `NStacks`. Its constructor takes `n` and `s`, the number of stacks and the number of slots.

Its methods are:
- `push(x, m)` puts the value `x` on top of stack `m`. It returns true if the value was stored, and false if the array has no free slot.
- `pop(m)` removes the top value of stack `m` and returns it. It returns -1 if stack `m` is empty.

The tests call the constructor once, then call `push` and `pop` in order, and compare every returned value with the expected one.

## Constraints

- `1 <= N <= S <= 1000`
- `1 <= Q <= 10^5` (the number of calls after the constructor)
- `1 <= X <= 10^5`
- `0 <= M <= N - 1`
