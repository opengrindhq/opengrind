You can scramble a string like this:

- A string of one letter stays as it is.
- A longer string is cut into two non-empty pieces, at any place. The two pieces either keep their order or swap places.
- Each piece is then scrambled in the same way, on its own.

You are given two strings of the same length, `s1` and `s2`. Return `true` if some scramble of `s1` gives `s2`, and `false` if none does. Keeping the order at every cut is allowed, so a string is a scramble of itself.

<figure data-figure="question"></figure>

## Constraints

- `s1.length == s2.length`
- `1 <= s1.length <= 30`
- `s1` and `s2` contain only lowercase English letters.
