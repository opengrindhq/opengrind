You are given a list of lowercase words, `words`, and an integer `k`. The same word may appear more than once.

For each index `i`, take `words[i]` out and look at the words that remain. Find the longest prefix that at least `k` of them start with. Its length is the answer for index `i`. A whole word counts as a prefix of itself.

The answer is 0 when no prefix is shared by `k` of the remaining words. That includes the case where fewer than `k` words remain.

Each removal starts again from the full list. Return a list whose entry `i` is the answer for index `i`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= k <= words.length <= 10^5`
- `1 <= words[i].length <= 10^4`
- `words[i]` contains only lowercase English letters.
- The total length of all the words is at most `10^5`.
