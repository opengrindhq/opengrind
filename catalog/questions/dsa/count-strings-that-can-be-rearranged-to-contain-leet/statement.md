Count the strings of `n` lowercase English letters that can be rearranged to contain the word `leet`.

Rearranging means putting the same letters in any order. A string counts when at least one order of its letters has `leet` in it as four letters in a row. A string that already contains `leet` counts too.

<figure data-figure="question"></figure>

Two strings are different when they differ in any position, even if they hold the same letters. So `leet` and `teel` are counted separately.

The count can be very large. Return it modulo `10^9 + 7`.

## Constraints

- `1 <= n <= 10^5`
