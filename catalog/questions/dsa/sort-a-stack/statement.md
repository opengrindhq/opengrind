A stack holds `N` integers. Sort it into descending order, with the largest value at the bottom and the smallest on top.

The stack is given as a list. The first element is the bottom, and the last element is the top.

<figure data-figure="question"></figure>

You may use only recursion and four stack operations:

- `push` adds a value on top.
- `pop` removes the top value.
- `top` reads the top value.
- `is_empty` says whether the stack has no values.

Loops such as `for` and `while` are not allowed. The tests check only the final stack, so keeping to this rule is up to you.

Change the stack in place and return nothing. In Java the stack is an array of fixed length, so treat its first values as the stack and keep track of how many there are.

Values may repeat, and they may be zero or negative.

## Constraints

- `1 <= N <= 100`
- `-10^9 <= stack[i] <= 10^9`
