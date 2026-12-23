## Pattern

Simulate long multiplication: add every pair of digits into a column for its place, then carry once from right to left.

## Key insight

Each pair of digits, one from each number, always lands in the same column of the answer. So the products can be added in any order, and the carrying can wait until the end.

## Questions that lead there

1. Show `question`. You may not turn the strings into numbers. What can you do with single digits?
2. If all you could do was add two strings, how would you get 15 times 27? Show `copies`, then step through it.
3. Why does the row for the 2 end in a zero?
4. How many additions did those two digits need? What do you know that would replace seven of them?
5. In 5 × 2, the 5 counts ones and the 2 counts tens. What does the 10 count?
6. For digits at positions `i` and `j`, which column is that? Show `pairs` and step through it, one pair at a time.
7. Two pairs met in the tens column. Why is it fine to add them?
8. The columns hold 2, 17 and 35. Is that already the right value? What is wrong with it?
9. Which column do you tidy first, and why? Show `sweep`, then step through it.
10. Which zeros do you drop at the end, and which must stay?

## Traps

- **Not carrying.** Ask what a column total of 18 looks like in the answer. Let them run `middle-carry`.
- **Dropping every zero.** Ask what is left when one number is zero. Let them run `zero-first`.
- **Off by one column.** Ask which column the two last digits go in. Let them run `single-digits`.

## Prerequisites

- Place value: ones, tens, hundreds.
- Long multiplication on paper.
- Reading a string digit by digit.
