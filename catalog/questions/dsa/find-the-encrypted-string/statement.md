You are given a string `s` and an integer `k`. Think of `s` as a loop: after the last letter comes the first one again.

For each position `i`, start at `s[i]` and count `k` places forward along the loop. The letter you land on is the letter at position `i` of the answer.

Always read from the original `s`, never from letters already replaced. Return the new string.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 100`
- `1 <= k <= 10^4`
- `s` consists only of lowercase English letters.
