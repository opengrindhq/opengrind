## Recurse on the term before

Term 1 is `"1"`. For any larger `n`, describe term `n - 1` and return the result. This follows the definition word for word, and each call makes one step. It is correct and clear.

Each call adds a stack frame, and the work for each step is the same as the loop below. With n at most 30 the stack is never deep, but the approach does not show what the loop shows: the sequence is just the same step repeated.

## Loop from the first term

Start with `"1"` and repeat the describing step `n - 1` times. One step walks the characters of the current term. It keeps a count for the run it is in and a digit, and each time the digit changes it writes the count and the digit, then starts a new count at one. After the walk, it writes the last run too.

Take `n = 5`. The terms are `1`, `11`, `21`, `1211`, and then `111221`. In the step from `1211`, the runs are one `1`, one `2`, then two `1`s. Those give `11`, `12` and `21`, so the next term is `111221`.

The loop runs `n - 1` times, and each step costs the length of the term it reads. The last term has L digits, and the terms before it are shorter, so the total time is O(L). The space is O(L) for the current term and the next one.
