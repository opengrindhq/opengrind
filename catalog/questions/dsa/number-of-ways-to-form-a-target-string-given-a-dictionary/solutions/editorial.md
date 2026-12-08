## Add up every earlier column

For each column, count how many words hold each letter there. Let `ends[k]` be the number of ways to spell the letters so far with the latest letter taken from column `k`. For the first letter, `ends[k]` is just its count in column `k`.

For each next letter, the new `ends[k]` is that letter's count in column `k` times the sum of the old `ends` over every column before `k`. This is correct. But each letter adds up to `L` earlier columns for each of `L` columns, where `L` is the word length. For a target of length `m` that is O(m · L²) time, and O(L) space.

## Walk the columns once

Keep `ways[i]`, the number of ways to spell the first `i` letters using only the columns seen so far. A new column can extend any prefix: `ways[i]` gains `ways[i - 1]` times the number of words that hold `target[i - 1]` in this column.

Go from the longest prefix down to the shortest. Then `ways[i - 1]` still holds the count from before this column, so each column is used at most once. The answer is `ways[m]`.

Walk through the words `["ab", "ab"]` with target `"ab"`. Start with `ways = [1, 0, 0]`. Column 0 holds an `a` in both words, so `ways[1]` becomes `0 + 1 × 2 = 2`, and `ways[2]` stays 0. Column 1 holds a `b` in both words, so `ways[2]` becomes `0 + 2 × 2 = 4`, and `ways[1]` stays `2`. The answer is `ways[2] = 4`.

Time is O(n · L + m · L) for `n` words of length `L` and a target of length `m`. Space is O(m).
