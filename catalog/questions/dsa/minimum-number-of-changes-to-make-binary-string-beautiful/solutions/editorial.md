## Count mismatched adjacent pairs

Any valid piece of length 2k can be cut into k pieces of length 2, so nothing is lost by thinking in pairs. Because every piece in a valid partition must have an even length, every boundary between pieces must occur at an even index. This forces the characters at indices `2i` and `2i + 1` to belong to the same piece, meaning they must match.

If `s[2i] == s[2i + 1]`, no changes are needed for that pair. If `s[2i] != s[2i + 1]`, flipping either character makes them match, costing exactly 1 change. Since the pairs are completely disjoint and non-overlapping, their choices do not affect one another. The minimum total changes is simply the count of pairs `(s[2i], s[2i + 1])` where `s[2i] != s[2i + 1]`.

Walkthrough on `s = "0110"`:
- Pair 0: `s[0] = '0'` and `s[1] = '1'`. They differ, so 1 flip is needed.
- Pair 1: `s[2] = '1'` and `s[3] = '0'`. They differ, so 1 flip is needed.
- Total flips: `1 + 1 = 2`.

Flipping `s[0]` to `'1'` and `s[3]` to `'1'` produces `"1111"`, which is a valid beautiful string.

This approach requires a single linear pass: O(n) time and O(1) space.
