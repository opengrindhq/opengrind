## Pattern

Count by common divisor, from the largest down: count the pairs that share `d`, then subtract the ones whose gcd is a bigger multiple of `d`. This is inclusion-exclusion.

## Key insight

Pairs that share `d` are easy to count: square the number of multiples of `d`. Each of those pairs has a gcd of `d`, `2d`, `3d` and so on. If the bigger ones are already counted, take them away and only gcd `d` is left.

## Questions that lead there

1. Show `question`. Name one pair here with gcd 2, and one where both numbers are even but the gcd isn't 2.
2. How would you count with no cleverness at all? Show `test-all`, then step through it.
3. Why don't 2 and 4 count when `g` is 1? How many pairs is this for 100,000 numbers?
4. Show `divide-out` up to the range. Which numbers can never be in a pair we want? Then show the ones left out.
5. If you divide every number left by `g`, what happens to each pair's gcd? Now show the smaller range.
6. In the numbers from 2 to 6, how many pairs have both numbers even? Can you say it without listing them?
7. Do all of those pairs have gcd 2? Which ones don't?
8. If you already knew how many pairs have gcd 4 and gcd 6, what would you do with them?
9. So which `d` should be settled first? Show `settle`, then step through it.
10. At `d = 2`, why is box 3 not taken away?

## Traps

- **Counting every pair of multiples of g.** Ask: "Can two multiples of g share something bigger?" Let them run `trap-small-range`, which gives 9 and not 4.
- **Going from the smallest d up.** The bigger boxes are still empty, so nothing is taken away. Let them run `trap-small-range` again.
- **Taking away shared counts, not exact ones.** Subtracting every pair that shares 2, then 3, then 4 removes some pairs more than once. Let them run `example-4`, which gives 9 and not 12.
- **Rounding low / g down.** That lets in a number below the range. Let them run `example-3`, which no longer gives 3.
- **Counting each pair once, whatever its order.** (2, 3) and (3, 2) are two pairs. Let them run `trap-small-range`, which gives 2 and not 4.
- **A 32-bit count.** In C++ or Java the square of 100,000 doesn't fit. Let them run `all-coprime-full`.

## Prerequisites

- What a greatest common divisor is.
- Counting the multiples of a number in a range with integer division.
