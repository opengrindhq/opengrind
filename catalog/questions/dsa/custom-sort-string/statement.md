Two strings are given. `order` lists some lowercase letters in a custom order, and every letter in it is different from the others. `s` is the text to rearrange.

Rearrange the letters of `s` so that when two letters both appear in `order`, they come out in the same sequence as they do in `order`. If letter `x` comes before letter `y` in `order`, then every `x` in the result must come before every `y`. Letters that do not appear in `order` may go anywhere in the result.

Return any rearrangement of `s` that follows this rule.

## Constraints

- `1 <= order.length <= 26`
- `1 <= s.length <= 200`
- `order` and `s` consist of lowercase English letters.
- All the letters in `order` are different.
