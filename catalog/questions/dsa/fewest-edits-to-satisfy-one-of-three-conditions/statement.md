You have two strings, `a` and `b`, made of lowercase letters. One operation replaces one character of either string with any lowercase letter.

Make at least one of these three rules true:

- Every letter of `a` comes strictly earlier in the alphabet than every letter of `b`.
- Every letter of `b` comes strictly earlier in the alphabet than every letter of `a`.
- `a` and `b` are made of one repeated letter, the same letter in both.

Strictly earlier means the two strings share no letter.

Return the fewest operations needed. It is 0 when a rule already holds.

<figure data-figure="question"></figure>

## Constraints

- `1 <= len(a), len(b) <= 10^5`
- `a` and `b` contain only lowercase English letters.
