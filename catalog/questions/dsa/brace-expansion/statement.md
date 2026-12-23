You are given a string `s` that stands for a list of words. Reading left to right, `s` says what each place in a word allows:

- A plain letter allows only that letter.
- A group in curly braces, with commas between its letters, allows any one of them. So `{x,y}` allows `x` or `y`.

A word takes one letter for each place, in order. Return every word that `s` can stand for, in alphabetical (lexicographical) order.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 50`
- `s` consists of `{`, `}`, `,` and lowercase English letters.
- `s` is well formed: every opening brace has a closing brace, and braces never nest.
- Each option in a group is a single letter, and the letters in a group are all different.
