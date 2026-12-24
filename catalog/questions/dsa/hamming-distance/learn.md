## Pattern

XOR to mark where two numbers differ, then count the 1s by clearing the lowest one each time.

## Key insight

The XOR of two numbers has a 1 exactly in the columns where they differ. So the distance is the number of 1s in one number.

## Questions that lead there

1. Show `question`. Which columns hold two different digits? How many is that?
2. How would you read just the last binary digit of a number? How would you get to the next one?
3. So how would you count the columns one at a time? Show `columns`, then step through it.
4. One number may run out of digits first. When is it safe to stop?
5. Look at the finished bottom row. What does a 1 in it mean, and which single operation on x and y gives that whole row?
6. Now only the 1s in that row matter. Take 24, which is 11000. What does it look like after you subtract 1?
7. Which digits changed, and what is left if you AND the two?
8. How many passes will that take for x = 18 and y = 11? Show `clear-ones`, then step through it.
9. What happens when x and y are equal?

## Traps

- **Stopping when the shorter number runs out.** Ask: "What if one number is 0?" Let them run `only-y-bits`.
- **Looking at only 30 columns.** The limit has 31 binary digits. Ask how high the highest column is. Let them run `one-bit-high`.
- **Counting the 1s of one number only.** Ask what the other number changes. Let them run `only-y-bits`.
- **Subtracting instead of using XOR.** Ask what a borrow does to the other columns. Let them run `alternating-small`.

## Prerequisites

- Writing a number in binary, and what each place is worth.
- The bitwise operators AND, XOR and right shift.
