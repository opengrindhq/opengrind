## Keep the operands in a stack

Read the tokens from left to right. A number goes onto a stack of values waiting to be used. When an operator comes, it works on the two values most recently pushed. Pop them, apply the operator, and push the result back. The operator's left operand is the one pushed first, so pop the right operand first and then the left one.

For division, truncate toward zero. Most languages round toward zero for integer division, but some round down for negative numbers. Check that before relying on it.

Each token is pushed or popped once, so this is O(n) time. The stack can hold up to n values, so the space is O(n).

Take the second example, `8 3 - 2 /`:

| Token | Stack after | What happens |
|---|---|---|
| `8` | 8 | push |
| `3` | 8, 3 | push |
| `-` | 5 | 8 minus 3 |
| `2` | 5, 2 | push |
| `/` | 2 | 5 divided by 2 is 2.5, truncated to 2 |

The answer is 2. There is one value left at the end, which is the result.
