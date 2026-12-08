You have two strings, `a` and `b`, made of lowercase letters. An operation replaces one character of either string with a lowercase letter of your choice.

Make one of these three things true with as few operations as possible:

- Each letter of `a` comes strictly earlier in the alphabet than each letter of `b`, so no letter appears in both.
- Each letter of `b` comes strictly earlier in the alphabet than each letter of `a`.
- Both `a` and `b` are made of one repeated letter, and it is the same letter in each.

Return the fewest operations needed.

## Constraints

- `1 <= len(a), len(b) <= 10^5`
- `a` and `b` contain only lowercase English letters.
