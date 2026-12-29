You are given a string `s`. In one removal, you pick some of its letters and take them out. The picked letters, read in order, must be a palindrome: the same forwards and backwards. They need not be next to each other.

Removing `k` letters scores `k * k`. The letters that remain close up and keep their order. You keep removing until the string is empty.

<figure data-figure="question"></figure>

Return the highest total score you can reach.

## Constraints

- `1 <= s.length <= 12`
- `s` contains only lowercase English letters
