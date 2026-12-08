## Compare with every earlier letter

Build the ideal string one letter at a time. Let `dp[i]` be the longest ideal string that ends at position `i` of `s`. It starts at 1, the letter alone. For each earlier position `j` whose letter is within `k` of letter `i`, the string can be extended, giving `dp[j] + 1`. Take the largest value found.

This is correct and short. It checks every pair of positions, though, which is about 5 billion pairs for 100,000 letters. That is O(n²) time.

## Track the best length for each letter

Only the last letter of an ideal string decides what may come next. So for each of the 26 letters, keep the best length of an ideal string that ends with that letter. Call it `best[c]`.

When a letter `x` arrives, any ideal string ending with a letter from `x - k` to `x + k` can be extended by it. The range includes `x` itself, so earlier copies of the same letter count too. The new best for `x` is one more than the largest of those values. Then move on.

Take `s = "bcdbz"` with `k = 1`. Only the values that change are shown.

| Letter | Letters within k | Best ending here | Stored |
|---|---|---|---|
| b | a to c | 1 | b = 1 |
| c | b to d | 2 | c = 2 |
| d | c to e | 3 | d = 3 |
| b | a to c | 3 | b = 3 |
| z | y to z | 1 | z = 1 |

The answer is the largest stored value, 3.

The work is 26 steps for each of the `n` letters, so the time is O(26·n), which is O(n) for the fixed alphabet. The space is one number per letter.
