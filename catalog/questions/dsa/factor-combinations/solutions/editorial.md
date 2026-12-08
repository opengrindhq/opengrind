## Search factors in non-decreasing order

Build each combination from the smallest factor up. Keep every factor no smaller than the one before it. Then each combination is built in exactly one order, and the last factor is always whatever is left over.

For a left-over value `left` and a smallest allowed factor `f`, try each `f` while `f * f` is at most `left`. If `f` divides `left`, the pair `f` and `left / f` is a combination. Then recurse on `left / f`, using factors no smaller than `f`, to find the longer products that start with the same factors.

Walk-through on `18`:

| Call | Factor tried | Left over | Combination recorded |
|---|---|---|---|
| top | 2 | 9 | 2 and 9 |
| under 2 | 3 | 3 | 2, 3 and 3 |
| top | 3 | 6 | 3 and 6 |

Nothing else divides 18 at or below its square root, so the answer is three combinations: `2 times 9`, `2 times 3 times 3` and `3 times 6`.

The trial stops at the square root of what is left, so each step is about O(sqrt(n)) work. The total depends on how many combinations exist. The recursion depth is at most log2(n), so the extra space is O(log n).

Trying every factor in any order also finds the answer, but it repeats the same work and runs too slowly for large `n`.
