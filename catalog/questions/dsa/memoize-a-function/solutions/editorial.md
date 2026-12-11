Plain recursive Fibonacci asks for the same small values over and over, so its work grows exponentially with `n`. Both answers below keep each result once it is known. Since the function is pure, a kept result is always right.

## Generic memoize wrapper, recursion through the cache

Write `memoize` once. It returns a wrapper that owns a map keyed by the whole argument list, as a tuple or a joined string, so `f(1, 2)` and `f(2, 1)` get different slots. If the key is stored, the wrapper returns the result. If not, it runs the function, stores the result and returns it. The step that matters is that Fibonacci's own recursive calls go to the wrapper, not to the bare function. Then each value is run only the first time anyone asks for it, so `compute_count()` is the number of distinct values stored.

Test for the key, not for a truthy value: fib(0) is 0, and a stored 0 must count as found.

Time: `O(1)` for a stored result, `O(m)` in all for `m` new values, so `O(n)` for the first `call(n)`. Space: `O(n)` for the map, plus `O(n)` stack depth. At `n = 1000` that depth passes Python's default recursion limit, so raise it.

## Fill the cache from the bottom

The recursion for `n` asks for every value from `n` down to 0. A loop from 0 up to `n` can store the same keys, skipping ones already there, using the two values below each one. The count is the number of keys stored, as with the recursion. Time `O(n)` for a miss and `O(1)` for a hit; space `O(n)`; no deep stack.

## Walkthrough of Example 1

A fresh object gets `call(5)`, `compute_count()`, `call(5)`, `compute_count()`.

| Step | What happens | Count |
|---|---|---|
| `call(5)` | 5 asks for 4, then 3, 2, 1 and 0. Each is missing and runs once. Coming back up, fib(2) is 1, fib(3) is 2, fib(4) is 3, fib(5) is 5; the second requests are all hits. | 6 |
| `compute_count()` | returns 6 | 6 |
| `call(5)` | 5 is stored: return 5 without running anything | 6 |
| `compute_count()` | returns 6 | 6 |
