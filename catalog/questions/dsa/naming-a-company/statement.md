You are given an array `ideas` of different words, each made of lowercase letters. A company name is built from two of them like this.

Pick two different words from `ideas`, and call them `ideaA` and `ideaB`. Swap their first letters with each other. This gives two new words: `ideaA` with its first letter replaced by the first letter of `ideaB`, and `ideaB` with its first letter replaced by the first letter of `ideaA`. The pair is valid only when both new words are missing from `ideas`. When it is valid, the company name is the two new words joined by one space, in the order you picked them.

Return the number of distinct company names that can be formed this way.

## Constraints

- `2 <= ideas.length <= 5 * 10^4`
- `1 <= ideas[i].length <= 10`
- Every `ideas[i]` consists of lowercase English letters.
- All the words in `ideas` are different.
