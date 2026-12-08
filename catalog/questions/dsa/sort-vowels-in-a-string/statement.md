You are given a string `s` made of English letters. Build a new string `t` in which:

- every consonant is in the same position as in `s`, and
- the vowels, read from left to right, appear in non-decreasing order of their character codes.

Treat `a`, `e`, `i`, `o` and `u` as vowels, in either case. Every other letter is a consonant. Character codes put uppercase letters before lowercase ones, so `E` comes before `a`.

Return `t`.

## Constraints

- `1 <= s.length <= 10^5`
- `s` consists only of uppercase and lowercase English letters.
