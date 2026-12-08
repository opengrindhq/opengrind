Call two words *friends* when they are the same word, or when one turns into the other after swapping the letters at two different positions. Friendship is passed along: if `A` is a friend of `B`, and `B` is a friend of `C`, then `A`, `B` and `C` belong to the same group, even if `A` and `C` are not friends themselves.

Every word in `strs` has the same length, and every word is an anagram of every other word, so the letters are always the same and only their order differs.

Return how many groups the words fall into.

## Constraints

- `1 <= strs.length <= 300`
- `1 <= strs[i].length <= 300`
- `strs[i]` contains lowercase letters only.
- Every word has the same length and is an anagram of every other word.
