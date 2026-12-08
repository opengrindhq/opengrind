You are given `N` words, `words`, and an array `costs` of length `N`. Reversing `words[i]`, which turns its letters around, costs `costs[i]`. Each word can be reversed once or left as it is. A word that is left alone costs nothing.

Choose which words to reverse so the words end up in lexicographic order: each word is less than or equal to the word after it. Return the smallest total cost of the reversals you make. If no choice puts the words in order, return -1.

## Constraints

- `1 <= words.length <= 10^5`
- `words.length == costs.length`
- `1 <= words[i].length <= 10`
- Each word uses only lowercase English letters.
- `0 <= costs[i] <= 10^4`
