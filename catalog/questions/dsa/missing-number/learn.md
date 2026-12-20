## Pattern

Every number from 0 to n shows up once as a position or the length, and once more as a value, except the missing one. Fold them all together with exclusive-or, and each pair cancels.

## Key insight

`x ^ x` is 0 and the order never matters. So a number folded in twice disappears, and the one number folded in only once is what is left.

## Questions that lead there

1. Show `question`. The list holds n numbers, and n + 1 numbers run from 0 to n. How would you find the one left out with no cleverness at all?
2. If the list were sorted, which number would each position hold while nothing below it is missing?
3. Show `sort-scan`, then step through it. When a position holds more than its own number, why can that number be nowhere else in the list?
4. What does the sorted walk return when every position holds its own number?
5. Sorting costs O(n log n). Which store answers "is this number in the list?" in one lookup?
6. Show `set-lookup`, then step through it. Up to which number must the questions run?
7. The set costs O(n) memory. Which numbers does the list give you for free, without reading its values?
8. Every number from 0 to n is a position or the length. How many times does each one show up, counting the values too?
9. Which operation makes a number that shows up twice disappear, whatever the order?
10. Show `xor-pairs`, then step through it. Which row is tinted only once at the end, and why is that the answer?

## Traps

- **Forgetting that n can be the answer.** Ask: "What if the missing value is the largest one?" Let them run `missing-largest`.
- **Scanning sorted values but not checking zero.** Ask: "What is the first value you compare against?" Let them run `missing-zero`.
- **Starting the exclusive-or at 0.** Ask: "Which number from 0 to n is never a position?" Let them run `example-3`.

## Prerequisites

- Arrays and a single pass over them.
- Sets for fast membership tests.
- Exclusive-or on whole numbers, bit by bit.
