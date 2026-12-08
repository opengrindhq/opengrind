## Try every split

Read `s3` from the front. Each letter must come from `s1` or from `s2`, and the search tries both whenever both match. The search is correct, but it treats each path separately, so when many letters match, the same pair of positions is searched again and again. In the worst case that is about 2 to the power of (m + n) paths: far too slow for 100-letter strings.

## Fill a table of prefix pairs

Let `dp[i][j]` be true when the first `i` letters of `s1` and the first `j` letters of `s2` can weave into the first `i + j` letters of `s3`. Then `dp[i][j]` is true when either:

- `dp[i-1][j]` is true and `s1[i-1]` equals `s3[i+j-1]`, or
- `dp[i][j-1]` is true and `s2[j-1]` equals `s3[i+j-1]`.

Each cell needs only the two cells before it, so the table can be kept as one row, updated in place. Lengths that do not add up are false straight away.

Walk through `s1 = "ab"`, `s2 = "cd"`, `s3 = "acbd"`. After the first row, the row is true, false, false: only `s2` at zero letters is a weave. Row one (taking `a` from `s1`) becomes true, true, false. Row two (taking `b`) becomes false, true, true. The last cell, `dp[2][2]`, is true, so the answer is true.

The table has (m + 1) × (n + 1) cells, each filled in constant time, so the time is O(m × n). Keeping one row gives O(n) extra space. At these limits, 100 by 100, that is 10,000 steps.
