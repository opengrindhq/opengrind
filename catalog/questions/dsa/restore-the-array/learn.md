## Pattern

Count the lists by their last number, building each count from the counts for fewer digits.

## Key insight

Take the last number away, and what is left is a list that prints fewer digits. So the count for an end is the sum of the counts at every start where a valid last number begins. A number with more digits than `k` is bigger than `k`, so only the nearest few starts can be valid.

## Questions that lead there

1. Show `question`. Can 0 be a number in the list? Can 21? Can 01?
2. Every list ends with some number. Which numbers can come last here? Show `last-number`, one group at a time.
3. Cover the last number. What do the digits that are left have to be?
4. Why can we add the two groups? Could one list be in both?
5. How many lists print no digits at all, and why isn't it 0?
6. So how do you get the count for one end from the earlier counts? Show `every-start`, then step through it.
7. How many starts is that in total for 100,000 digits?
8. Look at the pieces that never fit. Which could you have skipped without reading them, and how do you know?
9. How many digits can a number in the list have at most? Show `look-back`, then step through it.
10. A piece has as many digits as `k`. Is that enough to accept it?

## Traps

- **Checking only the number of digits.** Ask: "Is 25 small enough when k is 10? Both have two digits." Let them run `digit-count-trap`.
- **Stopping at nine digits.** Ask how many digits the largest k has. Let them run `ten-digit-piece`.
- **Letting a number start with 0.** Ask: "Could the list 1, 0 have been printed?" Let them run `zero-after-one`.
- **Leaving k itself out.** Ask whether a number may be equal to k. Let them run `all-ones-tight`.

## Prerequisites

- Reading part of a string as a number.
- Counting by splitting into groups that don't overlap, and adding.
- Filling a list from left to right, where each value uses earlier ones.
