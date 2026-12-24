You are given two strings of lowercase letters. The letters of `order` are all different, and they set a custom sequence. The string `s` is the text to rearrange.

<figure data-figure="question"></figure>

Rearrange the letters of `s` to follow that sequence. If letter `x` comes before letter `y` in `order`, every `x` in the result must come before every `y`.

Keep every copy of every letter of `s`, and add none. A letter of `s` that is not in `order` may go anywhere in the result. A letter of `order` that is not in `s` is not used.

Return any result that follows these rules.

## Constraints

- `1 <= order.length <= 26`
- `1 <= s.length <= 200`
- `order` and `s` consist of lowercase English letters.
- All the letters in `order` are different.
