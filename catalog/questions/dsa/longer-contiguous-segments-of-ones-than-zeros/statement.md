Given a binary string `s`, made only of the characters `0` and `1`, decide whether its longest block of 1s is strictly longer than its longest block of 0s.

A block is a stretch of one character that sits side by side with no break, so `111` is a block of 3 ones. A block of 1s is a block made of 1s, and a block of 0s is a block made of 0s. If `s` has no 0s, its longest block of 0s has length 0. If `s` has no 1s, its longest block of 1s has length 0.

Return `true` if the longest block of 1s is strictly longer than the longest block of 0s, and `false` otherwise.

## Constraints

- `1 <= s.length <= 100`
- Each character of `s` is `0` or `1`.
