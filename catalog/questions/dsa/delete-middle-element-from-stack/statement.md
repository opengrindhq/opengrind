You are given a stack as a list of `n` integers. The first element of the list is the bottom of the stack, and the last is the top.

Remove the middle element and return what is left, as a list with the bottom element first. The other elements keep their order.

Positions count from the bottom, starting at 0.

- When `n` is odd, the middle is at position `(n - 1) / 2`.
- When `n` is even, there are two middle elements. Remove the first of them, at position `n / 2 - 1`.

<figure data-figure="question"></figure>

Values can repeat. A stack of one element becomes an empty list.

## Constraints

- `1 <= n <= 100000`
- `-10^9 <= stack[i] <= 10^9`
