## Pattern

Sum over many pairs by looking at one column at a time. A pair is counted in a column when its two members disagree there, and the number of disagreeing pairs in one column is quick to count.

## Key insight

A column adds one to a pair's distance exactly when the two numbers have different digits in it. So the total over all pairs is the sum, over all columns, of how many pairs disagree in that column. In one column that count is a single product, and no pair has to be looked at.

## Questions that lead there

1. How many pairs are there for 10,000 numbers? What does checking each one cost?
2. Pick one bit column. When does a pair disagree in it?
3. If 3 numbers have a 1 in that column and 5 have a 0, how many pairs disagree?
4. Does the same count work for every column? Do the columns affect each other?
5. How many columns do you need for numbers up to 10^9?

## Traps

- **Comparing everything with the first number.** Ask: "Which pairs never get looked at?" Let them run `first-compare-trap`.
- **Looking only at the low bits.** Ask how many bits a number up to 10^9 can have. Let them run `bit-twenty-set`.

## Prerequisites

- Binary digits, and what XOR of two numbers gives.
- Counting pairs in a list.
