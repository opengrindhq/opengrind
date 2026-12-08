An encrypted string is made of pieces. Each piece is a run of lowercase letters followed by a count written in decimal. The count is at least 1, has no leading zero, and is always present, even when it is 1. A piece stands for its letters repeated that many times, in order. Pieces are read one after another. The same letters may appear in several pieces in a row, and their repeats simply add up.

Given the encrypted string `s` and a position `k`, return the character at position `k` of the decrypted string. Positions start at 1. Return the character as a string of one letter.

## Constraints

- `2 <= s.length <= 10^5`
- `s` holds only lowercase letters and digits, and every letter run is followed by its count.
- `1 <= k <= M`, where `M` is the length of the decrypted string.
- `M <= 10^15`
