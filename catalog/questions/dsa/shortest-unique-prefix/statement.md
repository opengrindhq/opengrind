You are given a list of words. Every word is made of lowercase letters, and the words are distinct.

For each word, find its shortest prefix that no other word in the list starts with. That prefix is enough to pick the word out of the list. A prefix is the first few letters of a word.

Return one answer per word, in the same order as the input list.

## Constraints
- `1 <= words.length <= 10^4`
- Every word has at least one letter, and the total length of all words is less than `10^4`.
- The words contain only lowercase letters `a` to `z`.
- No word is a prefix of another word, so every word has a unique prefix.
