You are given a string `s` of lowercase letters and an integer `k`.

First, turn `s` into a number. Replace each letter with its position in the alphabet: `a` is 1, `b` is 2, and so on up to `z`, which is 26. Write these positions one after another, in the order of the letters, with nothing between them.

Then do `k` rounds. In each round, add up the digits of the number. The total is the number for the next round.

Return the number you have after `k` rounds.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 100`
- `1 <= k <= 10`
- `s` contains only lowercase English letters.
