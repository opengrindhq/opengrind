You are given a string `s` that stands for a list of words. Each position in a word may allow more than one letter.

Write a position that allows a single letter as that letter. Write a position that allows several letters as those letters in curly braces, separated by commas. So `{x,y}` allows `x` or `y`.

Inside one pair of braces the options are single letters, and they are all different. Braces never nest. The string is always well formed.

Return every word the string can stand for, sorted in lexicographical order.

## Constraints

- `1 <= s.length <= 50`
- `s` consists of `{`, `}`, `,` and lowercase English letters.
- `s` is well formed: every opening brace has a closing brace, and no braces nest.
- The letters inside one pair of braces are all different.
