## Count by the last number's length

Between every two digits you can cut or not cut. So 3,500 digits have 2^3499 ways to be split, far too many to try one by one. And whether a cut is allowed depends on the number before it.

### Shorter always means smaller

No number starts with a zero. So a number with fewer digits is always the smaller one: 9 comes before 10, and 99 before 100.

It's tempting to compare the pieces as text, since the input is text. The picture below runs that idea on `910`. Watch the second step, where text order puts 10 before 9.

<figure data-figure="as-text"></figure>

Text order is only safe when both numbers have the same number of digits. Then the first digit that differs decides, just as it does for numbers. So compare lengths first, and digits only on a tie.

### What can come before the last number?

Take some beginning of the string, and fix its last number. Say that number has `length` digits. The number before it falls into one of three groups:

- **Fewer digits.** It is smaller, so every such split counts.
- **The same number of digits.** It can only be the `length` digits right before the last number. One comparison decides for all these splits at once.
- **More digits.** It is bigger, so none of these splits count.

So for each beginning of the string, we only need its number of splits for each length of the last number. We never need the splits themselves.

The picture below fills those counts for `1210`. Each row is one beginning of the string, and each column is a length. The left grid counts one exact length. The right grid keeps the row's total so far, so all the shorter lengths are read from one cell. Watch the row for `1210` when the last number is 10: a shorter number before it is fine (blue), but 12 is too big (red).

<figure data-figure="by-length"></figure>

A count kept for each beginning, built from the counts of shorter beginnings, is dynamic programming. Row totals that replace a repeated sum are prefix sums.

The code stores only the totals, as `upto[end][length]`. One exact length is the difference of two totals side by side: `prev[length] - prev[length - 1]`.

### Why the count is right

Every split has exactly one last number, so it is counted in exactly one cell of its row. What comes before is a split of a shorter beginning, and that row is already full. The three groups cover every number that could come before.

Equal neighbours are allowed, since the list only must not go down. Using "smaller than" in the comparison returns 2 for `1111`, but the answer is 5.

When the last number has more digits than are left before it, the whole earlier row counts. Its final total is `prev[start]`. Reading `prev[length]` there runs past the end of the row.

### The remainder

Totals are kept modulo 10^9 + 7. So a later total can be smaller than an earlier one, and their difference can be negative. In C++, Java and JavaScript, add the modulus back before using it.

### Cost

There are about n²/2 cells, one for each beginning and length. Each does one addition and at most one comparison of up to `n` digits. That is O(n³) digit checks in the worst case, such as a string of all ones. For 3,500 digits it still runs in time, because comparing two stretches of text is one fast library call. The totals take O(n²) space.

The comparisons can be made constant time too. First fill a grid with how many digits match when you read on from positions `i` and `j`. If fewer than `length` match, the first different digit decides. That makes the whole solution O(n²) time, for another O(n²) of space.
