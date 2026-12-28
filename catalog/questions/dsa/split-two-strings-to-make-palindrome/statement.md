Two strings, `a` and `b`, have the same length. Choose one cut position and cut both strings there. Each string becomes a left piece and a right piece, and a piece may be empty.

The two cut strings can be joined in two ways:

- the left piece of `a`, then the right piece of `b`
- the left piece of `b`, then the right piece of `a`

A palindrome reads the same forwards and backwards. Return `true` if some cut position makes at least one of the two joins a palindrome. Return `false` if no cut position does.

<figure data-figure="question"></figure>

## Constraints

- `1 <= a.length == b.length <= 10^5`
- `a` and `b` contain only lowercase English letters
