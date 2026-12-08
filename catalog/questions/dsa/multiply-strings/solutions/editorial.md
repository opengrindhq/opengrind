## Repeated string addition

Work through the digits of `num2` from the right. For a digit `d` in place `p`, add `num1` to a partial total `d` times, then append `p` zeros to shift it into its place. Add each shifted partial product into the running total with a digit-by-digit addition of two strings.

Every step is a plain addition, so the answer is right. But each partial product is built by repeated addition, and every addition walks the whole number. The work grows with the length of `num2` times the length of the answer. It passes every test here, and it is easy to check by hand.

## Column sums

Number the digits of each string from the left, starting at 0. Make `n + m` columns for the answer, where `n` and `m` are the two lengths. The digit at position `i` of `num1` times the digit at position `j` of `num2` goes into column `i + j + 1`. Column 0 is left free for a final carry. So each pair of digits goes straight into one fixed column, and the pairs can be added in any order.

Once every pair is in, the columns can hold totals above 9. Sweep them from right to left and move each column's tens into the column on its left. The first column is never above 9, because the product fits in `n + m` digits. Drop the leading zeros at the end.

On `15 times 27`, with digits `1 5` and `2 7`, there are four columns, 0 to 3. The pairs go in like this: `1 × 2` into column 1, `1 × 7` and `5 × 2` into column 2, and `5 × 7` into column 3. That gives the columns `0, 2, 17, 35`. Carrying from the right gives `0, 4, 0, 5`, so the answer is `405`.

There are `n × m` digit pairs, so the build takes O(n × m) time and O(n + m) space.
