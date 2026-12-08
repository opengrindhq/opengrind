## Build every sorted string

A sorted string is a path through a small tree. Start with the first letter, which can be any vowel. Each next letter is the same as the last one or a later vowel. Walk every path until it reaches length `n`, and count the paths.

The number of paths is the number of sorted strings, so the count is correct. It is also fast enough at this size: `n` is at most 50, so the tree has a few hundred thousand leaves. Its time is O(C(n+5, 5)) and it uses O(n) space for the recursion. Use it to check your answer on small `n`, and say so in the interview if you give it.

## Five running counts

Track five numbers, one for each last vowel: how many sorted strings of the current length end in that vowel. For length 1, each count is 1.

To go one letter longer, a string ending in vowel `v` can come from any string whose last vowel is `v` or an earlier one. So the new count for `v` is the running total of the old counts up to `v`. Replace the five counts with those running totals, and repeat `n - 1` times. The answer is the sum of the five counts.

For `n = 3`:

| Length | Counts for a, e, i, o, u | Sum |
|---|---|---|
| 1 | 1, 1, 1, 1, 1 | 5 |
| 2 | 1, 2, 3, 4, 5 | 15 |
| 3 | 1, 3, 6, 10, 15 | 35 |

There are `n - 1` updates of five counts each, so this is O(n) time and O(1) space.
