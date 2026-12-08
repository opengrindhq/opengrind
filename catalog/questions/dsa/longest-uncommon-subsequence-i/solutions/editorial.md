### Method: Direct Comparison (Optimal)

An uncommon subsequence between two strings is any subsequence that appears in exactly one of them. Every string is a valid subsequence of itself with length equal to its own full length.

Consider what happens when we compare strings `a` and `b`:

1. **When `a = b`:**
   Every possible subsequence of `a` is identical to a subsequence of `b`, and vice versa. There cannot be any subsequence that belongs to one string without belonging to the other. Therefore, no uncommon subsequence exists, and the answer is `-1`.

2. **When `a != b`:**
   Consider the longer of the two strings (or either string if both have equal length). Without loss of generality, suppose `|a| >= |b|`:
   - String `a` is a subsequence of `a`.
   - Can string `a` be a subsequence of `b`?
     - If `|a| > |b|`, a subsequence cannot be strictly longer than the original string, so `a` cannot be a subsequence of `b`.
     - If `|a| = |b|` and `a != b`, the only subsequence of `b` having length `|b|` is `b` itself. Since `a != b`, string `a` cannot be formed as a subsequence of `b`.

In both cases where `a != b`, the entire string `a` is an uncommon subsequence. Its length is `|a| = max(|a|, |b|)`. Because no subsequence of either string can ever exceed this length, this is the maximum possible answer.

#### Walkthrough

For input `a = "star"` and `b = "moon"`:
- The length of `a` is `4` and the length of `b` is `4`.
- The two strings are not equal (`"star"` `!=` `"moon"`).
- The maximum length is `max(4, 4) = 4`.

#### Complexity

- **Time Complexity:** `O(min(|a|, |b|))` to check whether `a` and `b` are identical, stopping early on the first differing character.
- **Space Complexity:** `O(1)` auxiliary space.
