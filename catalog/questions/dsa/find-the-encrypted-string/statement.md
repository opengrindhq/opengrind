Think of `s` as a loop: the letter after the last one is the first one again. For each position `i` in `s`, count `k` places forward from `s[i]` along that loop. The letter you land on becomes the letter at position `i` of the answer.

Every letter is replaced at once, so each lookup reads from the original `s`. Return the new string.

## Constraints

- `1 <= s.length <= 100`
- `1 <= k <= 10^4`
- `s` consists only of lowercase English letters.
