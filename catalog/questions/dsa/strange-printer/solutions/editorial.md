## Recurse over every choice, without remembering answers

Look at the first letter of a stretch. It can be printed in its own turn, which leaves the rest of the stretch to print. Or its turn can also cover a later place that holds the same letter. Then the stretch between the two places and the part after the later place are left, each printed on its own.

Trying every choice this way gives the right answer. But the same smaller stretches are solved again and again, so the work grows exponentially with the length. It is far too slow at 100 letters.

## Fill a table of answers for every stretch

Let `dp[i][j]` be the fewest turns for the stretch from place `i` to place `j`. Fill the table from short stretches to long ones. For one stretch, the last letter can be printed in its own turn, which costs `dp[i][j-1] + 1`. Or it can share a turn with an earlier place `k` that holds the same letter. Then the stretch from `k+1` to `j-1` sits inside that turn and costs `dp[k+1][j-1]`, and the stretch up to `k` costs `dp[i][k]`. Take the smallest result.

Each entry looks at up to n earlier places, and there are about n²/2 entries, so the time is O(n³) and the table takes O(n²) space. At 100 letters that is at most about a million steps.

Take the first example, `s = "xyxxz"`. Single letters cost 1, and `dp[0][1]` for `"xy"` is 2. For `"xyx"` (places 0 to 2), printing the last `x` alone costs `dp[0][1] + 1 = 3`. Sharing a turn with the `x` at place 0 costs `dp[0][0] + dp[1][1] = 1 + 1 = 2`, so `dp[0][2] = 2`.

For `"xyxx"` (places 0 to 3), the last `x` alone costs `dp[0][2] + 1 = 3`. Sharing with place 2 costs `dp[0][2] + 0 = 2`, since nothing lies between places 2 and 3. So `dp[0][3] = 2`.

For the whole string, `z` is a new letter, so it costs `dp[0][3] + 1 = 3`. The answer is 3.
