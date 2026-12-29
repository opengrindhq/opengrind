You are given a list `lengths`, where `lengths[i]` is the number of characters in word `i`, and two integers `k` and `m`.

Break the words into rows. The words stay in the order given, every word goes in exactly one row, every row holds at least one word, and no row is wider than `k` characters.

Neighbouring words in a row are joined by one blank. So a row's width is the lengths of its words, plus one for each gap between them.

The room left over in a row is `k` minus its width. A row that leaves at most `m` scores +1. A row that leaves more scores -1. The last row counts like any other.

<figure data-figure="question"></figure>

Return the largest total score you can reach. It may be negative.

## Constraints

- `1 <= lengths.length <= 10^5`
- `1 <= lengths[i] <= k`
- `1 <= k <= 10^4`
- `0 <= m <= k`
