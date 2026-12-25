You get two strings, `s` and `part`. Find the leftmost copy of `part` in `s`, cut it out, and join the two sides.

Repeat this until what is left holds no copy of `part`. Copies that a join creates count too.

Return the string that is left. It may be empty.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 1000`
- `1 <= part.length <= 1000`, so `part` can be longer than `s`.
- `s` and `part` contain only lowercase English letters.
