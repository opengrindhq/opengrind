You are given a string `s` of lowercase letters and round brackets. The brackets are balanced: every `(` has its matching `)` later in the string. One pair can sit inside another.

Reverse the text inside each pair of matching brackets, starting with the innermost pairs and working outwards. Then remove all the brackets and return the letters that are left, in order.

<figure data-figure="question"></figure>

A pair may be empty. The string may have no brackets, and then it is returned as it is. If it has no letters, return the empty string.

## Constraints

- `1 <= s.length <= 2000`
- `s` holds only lowercase English letters, `(` and `)`
- the brackets in `s` are balanced
