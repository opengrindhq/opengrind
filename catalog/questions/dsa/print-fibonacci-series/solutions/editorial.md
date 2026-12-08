## Keep a pair and slide it

The sequence starts with 0 and 1, and each later number is the sum of the two before it. So you only need two values at a time: the current number and the next one. Keep them in `a` and `b`. Output `a`, then move the pair forward by setting `a` to `b` and `b` to `a + b`. Repeat n times.

In Python, this loop lives inside a generator: a function that uses yield to hand back one number at a time, without end. The caller takes just the first n. The other languages run the same loop and fill the list directly.

On the first example, `n = 7`, the pairs go like this:

| Pair (a, b) | Output | Next pair |
|---|---|---|
| (0, 1) | 0 | (1, 1) |
| (1, 1) | 1 | (1, 2) |
| (1, 2) | 1 | (2, 3) |
| (2, 3) | 2 | (3, 5) |
| (3, 5) | 3 | (5, 8) |
| (5, 8) | 5 | (8, 13) |
| (8, 13) | 8 | (13, 21) |

The seven outputs are 0, 1, 1, 2, 3, 5 and 8.

Complexity: O(n) time, since each number costs one addition. O(n) space for the returned list; the working state is only the pair, so O(1) extra. For n up to 70 the largest number is about 1.2 times 10^14, so 64-bit integers are safe.
