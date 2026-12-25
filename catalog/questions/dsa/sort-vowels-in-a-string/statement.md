You are given a string `s` of English letters. The vowels are `a`, `e`, `i`, `o` and `u`, in lowercase and in uppercase. Every other letter is a consonant.

Move the vowels, and only the vowels, to build a new string:

- Every consonant stays at the same position as in `s`.
- The vowels, read from left to right, go from the smallest character code to the largest.

Every uppercase letter has a smaller code than every lowercase one, so `O` comes before `a`.

<figure data-figure="question"></figure>

Return the new string. A string with no vowels comes back unchanged.

## Constraints

- `1 <= s.length <= 10^5`
- `s` consists only of uppercase and lowercase English letters.
