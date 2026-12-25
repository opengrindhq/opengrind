Build a string of exactly `n` letters, using only the vowels a, e, i, o and u. A letter may be used more than once, but each one limits what may come right after it:

- After a, only e.
- After e, only a or i.
- After i, any vowel except i.
- After o, only i or u.
- After u, only a.

The picture shows the same rules as arrows.

<figure data-figure="question"></figure>

The first letter can be any vowel. Return how many different strings can be built, modulo 1000000007.

## Constraints

- `1 <= n <= 2 * 10^4`
