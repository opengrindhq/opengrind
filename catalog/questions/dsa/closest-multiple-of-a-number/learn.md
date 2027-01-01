## Pattern

Floor division: round a number down to a multiple, then compare it with the next multiple up.

## Key insight

Multiples of `m` are `m` apart. So only two can be closest to `n`: the last one at or below it, and the next one up.

## Questions that lead there

1. Show `question`. Which multiple of 7 is closest to 20, and how did you decide?
2. How would you find it by testing integers one at a time? Where would you start, and in what order?
3. Show `outward`, then step through it. Why can we stop at the first multiple we meet?
4. Why is 8 tested before 12?
5. How many steps could that take when `m` is a billion?
6. How far apart are two multiples in a row? So how many of them could be closest to `n`?
7. How can one division give you the multiple at or below `n`? Show `two-sides`, then step through it.
8. What should the code return when the two distances are equal? Show `tie`.
9. What does rounding down do to -13 ÷ 5? Show `below-zero`.
10. What goes wrong if the code rounds toward zero instead? Show `toward-zero`.

## Traps

- **Rounding toward zero.** In C++ and Java, `/` does this. Ask which side of -5 the first multiple lands on. Let them run `negative-round-trap`.
- **Always taking the multiple below.** Ask how far 20 is from 14 and from 21. Let them run `example-2`.
- **Returning the upper multiple on a tie.** Let them run `tie-positive`, where 4 and 6 are both 1 away from 5.
- **Calling the language's own rounding on `n / m`.** Ask what it does with a half. Python's own rounding fails `tie-negative`. Rounding in C++, Java and JavaScript fails `example-1`.

## Prerequisites

- Integer division and remainders.
- Negative numbers on a number line.
