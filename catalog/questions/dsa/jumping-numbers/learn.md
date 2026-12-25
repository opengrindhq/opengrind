## Pattern

Make only the numbers that count, each from a shorter one, and let a queue hand them back smallest first.

## Key insight

Every longer jumping number is a shorter one with one more digit, one lower or one higher than its last digit. The smaller number always has the smaller children. So children that join a queue as their parents are kept come out already in order.

## Questions that lead there

1. Show `question`. Why does 21 count when 11 does not?
2. How would you find them all with no cleverness? Show `every-number`, then step through it.
3. In that grid, how many tests were wasted? What happens when `n` is near a billion?
4. Take 121 and remove its last digit. Is what is left still a jumping number? Is that always so?
5. Now go the other way. Which digits can follow a 2? Show `children` up to the children of 2, then the rest.
6. Which kept digit has no children, and which has only one?
7. Compare the children of 2 with the children of 3. Which ones are smaller, and why? Show the last stage of `children`.
8. When 1 is kept, 10 and 12 are found. Where should they wait so that 2 still comes first? Show `grow`, then step through it.
9. What goes wrong if we follow the children at once? Show `two-orders`.

## Traps

- **Only going up.** Ask which digits can follow a 1. Let them run `upward-trap`.
- **Following children at once.** Ask which number is kept right after 12. Let them run `unsorted-trap`.
- **Counting 9 and 0 as 1 apart.** Ask what the difference between 9 and 0 is. Let them run `nine-zero-trap`.
- **Giving zero children.** Ask what number 0 followed by 1 is. Let them run `single-digits`.
- **No stop at the front.** The queue starts with ten digits, even when n is small. Let them run `example-2`.

## Prerequisites

- Getting the last digit of a number with the remainder by 10.
- A queue, a line where items join at the back and leave at the front.
