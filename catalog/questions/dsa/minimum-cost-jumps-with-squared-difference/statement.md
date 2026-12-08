You have two arrays `a` and `b`, each of length `n`, and a whole number `k`.

You start at index 0 and must reach index `n - 1`. Each jump goes forward from an index `i` to a later index `j`, so `i < j`. The jump costs `(a[i] - a[j])^2 + b[j]`. Index 0 is where you start, so `b[0]` is never charged.

You may make at most `k` jumps. A single jump from index 0 straight to index `n - 1` is always allowed, so a route always exists.

Return the least total cost of a route from index 0 to index `n - 1` that uses at most `k` jumps.

## Constraints

- `2 <= n <= 3000`, where `n` is the length of both arrays
- `1 <= k <= 30`
- `0 <= a[i] <= 10^4` and `0 <= b[i] <= 10^4` for every index `i`
- The answer fits in a 64-bit signed integer.
