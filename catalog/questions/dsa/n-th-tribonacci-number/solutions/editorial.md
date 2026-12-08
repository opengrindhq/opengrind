## Recursion on the three terms before

Term `n` is the sum of terms `n - 1`, `n - 2` and `n - 3`. Write that rule as a recursive function with base cases for terms 0, 1 and 2. It is correct, and it is short.

But each call makes three more calls, and those calls repeat the same smaller terms many times over. The number of calls grows exponentially, by a factor of about 1.84 for each step in `n`. At `n = 37` that is billions of calls, too many for the time limit. Time O(1.84^n), space O(n) for the call stack.

## Keep the last three terms

Only the last three terms are ever needed to make the next one. So keep those three values and move them forward one step at a time.

Start with terms 0, 1 and 1. Each step, the next term is the sum of the three values, and the oldest value drops away. After `n` steps, the first value is term `n`.

Here is the walk for `n = 6`:

| Step | First | Second | Third | First holds |
|---|---|---|---|---|
| 0 | 0 | 1 | 1 | term 0 |
| 1 | 1 | 1 | 2 | term 1 |
| 2 | 1 | 2 | 4 | term 2 |
| 3 | 2 | 4 | 7 | term 3 |
| 4 | 4 | 7 | 13 | term 4 |
| 5 | 7 | 13 | 24 | term 5 |
| 6 | 13 | 24 | 44 | term 6 |

The loop runs `n` times and does constant work each time: O(n) time, O(1) space. The sum of three values can pass the 32-bit range one step past the answer, so the C++ solution keeps its values in 64-bit integers.
