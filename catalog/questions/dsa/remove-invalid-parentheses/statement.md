Given a string made of letters and parentheses, remove as few parentheses as you can so that the parentheses left in the string are valid. A string is valid when every opening parenthesis has a closing one after it, every closing parenthesis has an opening one before it, and the pairs are properly nested.

Return every distinct string you can make this way with the fewest removals. The order of the answers does not matter. Letters are never removed, and the characters that stay keep their order. If the string is already valid, nothing is removed and it is the only answer.

## Constraints

- `1 <= s.length <= 25`
- `s` consists of lowercase English letters and the characters `(` and `)`.
- `s` contains at most 20 parentheses.
