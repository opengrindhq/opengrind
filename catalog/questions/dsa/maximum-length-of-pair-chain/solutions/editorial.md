## Try every set of pairs

A set of pairs is a chain when, sorted by right number, each pair starts after the one before it ends. So you can check every subset and keep the biggest one that passes. That is correct, but a set of 1000 pairs has about 10^301 subsets. It only works for a handful of pairs: O(2^n · n) time.

## Longest chain ending at each pair

Sort by right number. For each pair, look at every earlier pair that ends before this one starts, take the longest chain that ends there, and add one. The answer is the largest value found. With at most 1000 pairs this is about a million checks, so it is fast enough here: O(n²) time, O(n) space.

## Take the pair that ends first

Sort by right number and walk through the list. Keep the right number of the last pair you took. Take the next pair if its left number is past that point.

Why it works: among the pairs that can come next, the one that ends first leaves the most room for everything after it. Taking a later-ending pair instead can only shrink the room, never grow it.

On the first example, `[[-3, -1], [0, 4], [5, 9], [2, 3]]`, sorted by right number gives `[-3, -1]`, `[2, 3]`, `[0, 4]`, `[5, 9]`.

| Pair | Left > last end? | Taken | Last end |
|---|---|---|---|
| `[-3, -1]` | starts first | yes | -1 |
| `[2, 3]` | 2 > -1 | yes | 3 |
| `[0, 4]` | 0 > 3? no | no | 3 |
| `[5, 9]` | 5 > 3 | yes | 9 |

Three pairs are taken. Sorting costs O(n log n) time, and the walk costs O(n), so the whole solution is O(n log n) time with O(1) extra space.
