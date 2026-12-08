You are given a string `s` made only of lowercase letters. Encode it one letter at a time:

- A vowel (`a`, `e`, `i`, `o`, `u`) moves forward to the next letter. So `a` becomes `b`, and `u` becomes `v`.
- Every other letter moves back to the previous letter. So `c` becomes `b`, and `z` becomes `y`.

Check the vowel rule first. The alphabet is circular: the letter after `z` is `a`, and the letter before `a` is `z`.

Return the encoded string. Each call handles one string.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only the letters `a` to `z`
