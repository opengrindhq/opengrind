## Scan B for each element

For each element `x` of `a`, loop over all of `b` and count the values at most `x`. That is correct, and it's simple. It costs one pass over `b` per element of `a`: `O(n * m)` time, `O(1)` extra space. With 100,000 numbers in each array, that's about `10^10` comparisons, which is too slow.

## Sort B, then search

Sort a copy of `b` once. In sorted order, the values at most `x` always come first, so they form a run at the start. The answer is the length of that run: the position of the first value above `x`. A binary search finds that position in O(log m) steps, and we do it once for each element of `a`.

Walk through example 1: `a = [4, 10]`, `b = [1, 4, 7, 12]`.

Sorted `b` is `[1, 4, 7, 12]`, already in order here.

- `x = 4`: the values at most 4 are 1 and 4. The first value above 4 is 7, at position 2. Answer 2.
- `x = 10`: the values at most 10 are 1, 4 and 7. The first value above 10 is 12, at position 3. Answer 3.

The result is `[2, 3]`.

Time: sorting `b` costs O(m log m), and each of the n searches costs O(log m), so O((n + m) log m) overall. Space: O(m) for the sorted copy. The brute force is O(n * m) time and O(1) space.
