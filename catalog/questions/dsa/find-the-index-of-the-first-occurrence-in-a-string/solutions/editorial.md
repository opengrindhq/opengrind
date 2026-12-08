## Try each start position

Every position where the needle could begin is a candidate. From each candidate, compare letters one at a time and stop at the first mismatch. If all letters match, that candidate is the answer. There are up to `n - m + 1` candidates and each one costs up to `m` letter comparisons, so the work is O(n × m) time and O(1) space. This is correct, and at the limit of 10,000 letters it still finishes. Its cost grows with the product of the two lengths, though, because it repeats the same comparisons after each mismatch.

## Failure table and one pass

Before reading the haystack, work out a table for the needle. For each prefix of the needle, the table holds the length of the longest proper prefix that is also a suffix of that prefix. This tells you how far back a partial match can fall after a mismatch and still be a live match.

Then read the haystack once. Keep `k`, the number of needle letters currently matched. On a mismatch, set `k` to the table entry just before it and try again. Never move backwards in the haystack. When `k` reaches the needle's length, the match began `m - 1` letters earlier. Building the table costs O(m), and the search costs O(n), so the total is O(n + m) time and O(m) space.

Walk through `haystack = "aaabaab"` with `needle = "aab"`. The table is `[0, 1, 0]`. Read `a`, `a` (k = 2), then `a` mismatches the needle's `b`, so k falls back to 1 and the `a` matches again (k = 2). Then `b` completes the needle at haystack position 3. The match started at 3 - 3 + 1 = 1.
