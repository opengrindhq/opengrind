You are given `n` words, all of the same length. Picture them as rows of letters, where column `c` is the letter at position `c` of every word.

You may delete any set of columns. Deleting a column removes it from every word. After the deletions, the words must be in lexicographic (dictionary) order: each word is less than or equal to the word after it.

Deleting every column leaves empty words, which count as in order. Return the fewest columns you must delete.

## Constraints

- `1 <= strs.length <= 100`
- `1 <= strs[i].length <= 100`
- Every word has the same length.
- Each word uses only lowercase English letters.
