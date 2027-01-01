## Pattern

Turn a range into one count minus another. Then count the pairs below a bound one binary digit at a time, by grouping the numbers by their first digits.

## Key insight

An XOR is below a bound exactly when, at the first digit where the two differ, the bound has a 1 and the XOR has a 0. The first digits of an XOR come only from the first digits of the two numbers. So each 1 in the bound needs only the sizes of the groups, never the pairs themselves.

## Questions that lead there

1. Show `question`. Why is 3 XOR 6 equal to 5, and is that pair nice?
2. How would you count the nice pairs with no cleverness at all? Show `every-pair`, then step through it.
3. Roughly how many pairs is that for 20,000 numbers?
4. Checking both ends of the range is awkward. Show `two-bounds`. How do two easier counts give the answer?
5. Why is the first bound `high + 1`, and not `high`?
6. Write the bound 6 as 110. Reading from the left, which starts make an XOR smaller than 6, whatever follows?
7. An XOR must start with 0. What does that say about the first digits of the two numbers?
8. An XOR must start with 10, and one number starts with 11. How must the other start?
9. Show `count-below`, then step through it. At the twos digit of 6, why do we multiply 1 by 2?
10. At the ones digit of 6, why is there nothing to count?
11. Could one pair be counted at two different digits?

## Traps

- **Forgetting to add one to the upper bound.** Ask whether a pair with XOR exactly equal to the upper end is nice. Let them run `trap-exact-high`.
- **Counting each pair of groups twice.** Ask how often the loop meets groups 11 and 01. Let them run `example-1`.
- **Pairing a number with itself.** Ask how many pairs a group of one number has. Let them run `min-pair-in-range`.
- **Counting at a digit where the bound has a 0.** Ask whether an XOR can drop below the bound there. Let them run `example-2`.

## Prerequisites

- Binary digits, and dropping the last ones with a right shift.
- What XOR gives, and that it undoes itself: if `a ^ b = c`, then `a ^ c = b`.
- Counting with a hash map.
