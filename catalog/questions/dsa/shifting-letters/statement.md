You are given a word `s` in lowercase letters, and a list `shifts` with one whole number for each letter of `s`.

Moving a letter one step turns it into the next letter of the alphabet: `a` becomes `b`. After `z` comes `a` again.

For each index `i`, move every letter from index 0 up to and including index `i` forward by `shifts[i]` steps.

Return the word after all the shifts.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 10^5`
- Every character of `s` is a lowercase letter from `a` to `z`.
- `shifts` has exactly as many entries as `s` has letters.
- `0 <= shifts[i] <= 10^9`
