## Pattern

Count a pattern that repeats every other step, using a formula instead of a loop.

## Key insight

Odd numbers come every other step. The count of odd numbers up to any point depends only on that point, so the count inside a range is the difference of two such counts.

## Questions that lead there

1. Write out the odd numbers from 4 to 9. What does the pattern look like?
2. A loop over a billion numbers is too slow. Can you count without visiting each one?
3. If you know how many odd numbers are at or below `high`, what extra do you need to remove?
4. What is the count of odd numbers below `low`? Be careful with the odd end.
5. Check your formula on a range where both ends are odd, and on one where they are even.

## Traps

- **Taking half the length.** Ask what happens when both ends are odd. Let them run `both-odd-ends`.
- **Halving the ends.** Ask what halving does to an odd number. Let them run `odd-single`.

## Prerequisites

- Integer division and remainders.
- Counting with a formula rather than a loop.
