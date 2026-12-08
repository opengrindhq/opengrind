You get a list `words` of distinct strings. Two different positions `i` and `j` form a palindrome pair when the word at `i` followed by the word at `j` reads the same forwards and backwards. Order matters, so `(i, j)` and `(j, i)` are separate pairs when both work. The two positions must differ.

Return every palindrome pair as a list `[i, j]`. The pairs can come back in any order.

Your algorithm must run in O(n · m²) time, where n is the number of words and m is the length of the longest word.

## Constraints

- `1 <= words.length <= 5000`
- `0 <= words[i].length <= 300`
- `words[i]` consists of lowercase English letters
- All the words are distinct.
