## Try every pair of starts

A shared substring is fixed by where it starts in each string. So for each start `i` in `str1` and each start `j` in `str2`, count how many letters match from there: keep going while `str1[i + k]` equals `str2[j + k]`. The largest count is the answer. This is correct, but when both strings are long and made of one repeated letter, each pair scans far. That is O(n * m * min(n, m)) time and O(1) space.

## Common run table

Let `best[i][j]` be the length of the shared run that ends with letter `i` of `str1` and letter `j` of `str2`. If the two letters differ, no shared run ends there, so the value is 0. If they match, the run extends the one ending just before both letters, which sits diagonally up and to the left: `best[i][j] = best[i-1][j-1] + 1`. The answer is the largest value in the table.

Each row needs only the row above it, so we keep just two rows. That gives O(n * m) time and O(m) space.

Walkthrough on banana and ananas. The run for `anana` is banana positions 1 to 5 against ananas positions 0 to 4. Along that diagonal the run grows one step at each match: 1, 2, 3, 4, then 5. Nothing longer appears anywhere in the table, so the answer is 5. A mismatch anywhere sends the cell back to 0, which is why a broken run never carries on.
