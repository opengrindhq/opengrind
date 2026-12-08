You are given two lists, `words` and `groups`, both of length `n`. Word `i` belongs to group `groups[i]`.

Pick some of the indices from `0` to `n - 1`, and keep them in increasing order, so that the picks form a subsequence. Every two neighbouring picks must satisfy both rules:

- The two words come from different groups.
- The two words have the same length and differ in exactly one letter position.

Return the picked words in their order, choosing as many as possible. If several choices give the longest list, return any one of them.

## Constraints

- `1 <= n == words.length == groups.length <= 1000`
- `1 <= words[i].length <= 10`
- `1 <= groups[i] <= n`
- All strings in `words` are distinct.
- `words[i]` consists of lowercase English letters.
