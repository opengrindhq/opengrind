You are given a list of lowercase words, `words`, and a number `k`. For each index `i`, picture the list with `words[i]` taken out.

For that shorter list, find the longest prefix that at least `k` of its words all start with. Its length is the answer for index `i`. The answer is 0 when no first letter is shared by `k` of the remaining words, which includes the case where fewer than `k` words are left.

Return a list whose entry `i` is the answer for index `i`.

## Constraints

- `1 <= k <= words.length <= 10^5`
- `1 <= words[i].length <= 10^4`
- `words[i]` contains only lowercase English letters.
- The total length of all the words is at most `10^5`.
