## Pattern

Group values by the one property that decides the result, then count pairs of groups by multiplying their sizes.

## Key insight

A 1 bit in both values appears in the OR and in the AND. A 1 bit in one value appears in the OR only. So a pair's score is the 1 bits of `a` plus the 1 bits of `b`, and values with the same number of 1 bits can be counted together.

## Questions that lead there

1. Show `question`. The number 6 appears twice. Does the second 6 add any new pairs?
2. How would you count the excellent pairs with no cleverness? Show `every-pair`, then step through it.
3. How many pairs is that for 100,000 different values?
4. Look at the rows for 1 and 2 in the finished grid. What do you notice, and what do 1 and 2 have in common?
5. Show `columns` with only the two values and the rows below them. In a column where both values have a 1, how many ones are in the OR and the AND together? Then show that column.
6. What about a column where only one value has a 1? And where neither does? Show those columns.
7. So what is the least you need to know about a value to score it with any other?
8. Which values can share a group? Show `build-groups`, then step through it.
9. Take any value from one group and any from another. How many pairs is that, and what does each one score? Show `pair-groups`, then step through it.
10. When a group is paired with itself, are any pairs missing or counted twice?

## Traps

- **Counting every copy.** Ask how many different values there are in 4, 4, 4. Let them run `repeated-values`.
- **Leaving out a value paired with itself.** Ask whether (a, a) can be excellent. Let them run `single-value`.
- **Counting each pair once instead of in both orders.** Ask whether (6, 1) and (1, 6) are the same pair. Let them run `example-1`.
- **Asking for more than k instead of at least k.** Ask what happens when the score is exactly k. Let them run `twos-line`.
- **Keeping the total in a 32-bit integer.** Ask how many ordered pairs 100,000 values make. In C++ or Java, let them run `random-big`.

## Prerequisites

- Binary numbers, and what OR and AND do to each digit.
- A set, which keeps each value once.
- Counting pairs between two groups by multiplying their sizes.
