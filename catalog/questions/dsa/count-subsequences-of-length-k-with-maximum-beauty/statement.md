You are given a string `s` of lowercase letters and an integer `k`.

Choose exactly `k` positions of `s` so that the letters at those positions are all different. Read in order, they spell a subsequence with no repeated letter. Call this a valid choice.

The **beauty** of a valid choice is found from its letters. For each letter in it, count how many times that letter appears in the whole of `s`, then add up those counts.

<figure data-figure="question"></figure>

Return how many valid choices have the largest beauty. Two choices are different when their positions differ, even if they pick the same letters.

The number can be huge, so return it modulo `10^9 + 7`. If there is no valid choice, return 0.

## Constraints

- `1 <= s.length <= 2 * 10^5`
- `1 <= k <= s.length`
- `s` has only lowercase English letters.
