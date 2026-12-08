Two strings, `a` and `b`, have the same length. Pick one cut position and cut both strings at that same spot. That splits `a` into a left piece and a right piece, and `b` into a left piece and a right piece. Either piece may be empty.

Join the left piece of `a` with the right piece of `b`. Then join the left piece of `b` with the right piece of `a`. Return `true` if at least one of the two joined strings is a palindrome, and `false` otherwise.

A palindrome reads the same forwards and backwards.

## Constraints

- `1 <= a.length == b.length <= 10^5`
- `a` and `b` contain only lowercase English letters
