A stack is given as a list of `n` values, with the bottom element first and the top element last.

Remove the middlemost element, so the stack ends up with one fewer element. Count positions from the bottom, starting at 0. When `n` is odd, the middle is the element at position `(n - 1) / 2`. When `n` is even, there are two middle elements, and the first of them, at position `n / 2 - 1`, is removed.

Return the remaining stack as a list, bottom element first.

## Constraints

- `1 <= n <= 100000`
- `-10^9 <= stack[i] <= 10^9`
