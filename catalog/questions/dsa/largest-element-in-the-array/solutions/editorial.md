## Sort, then take the last

Sort a copy of the array and return its last element. This is correct, because the largest value ends up at the end of a sorted list. The sort costs `O(n log n)` time, and the copy costs `O(n)` extra space. It is simple, but it does more work than the question needs.

## One pass with a running maximum

Start with the first element as the best value so far. Look at each later element once. If it is bigger than the best value, it becomes the new best value. When the pass ends, the best value is the largest element. This takes `O(n)` time and `O(1)` extra space, because each element is compared exactly once.

## Walkthrough

Take `arr = [4, -2, 7, 7, 0]`.

| Position | Value | Best after the step |
|---|---|---|
| 0 | 4 | 4 (start) |
| 1 | -2 | 4 |
| 2 | 7 | 7 |
| 3 | 7 | 7 |
| 4 | 0 | 7 |

The answer is 7. The second 7 does not replace the first, but it would give the same answer either way.
