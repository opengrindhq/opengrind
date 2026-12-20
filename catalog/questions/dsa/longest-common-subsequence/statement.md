You are given two words, `text1` and `text2`. Return the length of the longest word that is a subsequence of both.

A subsequence of a word is what is left after you remove any letters you like, with the rest kept in their order. The letters left need not be side by side. For example, `ct` is a subsequence of `cat`, but `tc` is not.

<figure data-figure="question"></figure>

A letter may appear more than once in a word. If the two words share no letter, return `0`.

## Constraints

- `1 <= text1.length, text2.length <= 1000`
- `text1` and `text2` contain only lowercase English letters.
