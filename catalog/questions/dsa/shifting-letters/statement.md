Take a word `s` written in small letters, and a list `shifts` with one whole number per letter of `s`.

A shift moves a letter on to the next letter of the alphabet. `a` becomes `b`, and `z` wraps round to `a`.

Work through the indices in order. For each index `i`, apply `shifts[i]` steps to every letter from position 0 up to and including position `i`. Each of these operations is applied to the string left by the one before it.

Return the string after all the operations.

## Constraints

- `1 <= s.length <= 10^5`
- Every character of `s` is a lowercase letter from `a` to `z`.
- `shifts` has exactly as many entries as `s` has characters.
- Each entry of `shifts` is a whole number from 0 to 10^9, inclusive.
