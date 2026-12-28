## Pattern

Brute force on a tiny input: list every placement of the two parentheses, work out each value, keep the smallest.

## Key insight

The digits outside multiply the sum inside, so no simple rule picks the winner. But a string this short has at most 20 placements, so we can measure them all.

## Questions that lead there

1. Show `question`. Read the placement under the expression out loud. What do the digits outside do?
2. What is it worth if both parentheses go at the very ends? What multiplies the sum then?
3. What would you try first to make the value small? If they say a small sum inside, show `smallest-inside`, then step through it.
4. At the last step, why is the smallest sum such a bad choice?
5. Wrapping the whole sum leaves nothing outside to multiply. Is that always best? Try a 1 at the front.
6. How many places can the left parenthesis go, and how many the right one? So how many placements is that for this example?
7. What is the most there can be with 9 digits?
8. Show `every-placement` at its start. What does one blank cell stand for? Then step through it.
9. When a side has no digits, which number do you use for it, and why?
10. Two placements tie. Which one does the code keep, and does it matter?

## Traps

- **Picking the smallest sum inside.** Ask what the digits outside do to that sum. Let them run `trap-seven`.
- **Using zero for an empty side.** Ask what the whole sum would then be worth. Let them run `example-2`.
- **Always leaving a digit outside on the left.** Ask where the left parenthesis can go when the first number has one digit. Let them run `example-1`.
- **Always leaving a digit outside on the right.** The right parenthesis may go at the very end. Let them run `nine-then-one`.
- **Always wrapping the whole sum.** Ask what a 1 outside costs. Let them run `repeated-ones`.

## Prerequisites

- Cutting a string into pieces and reading digits as a number.
- Two nested loops.
- Keeping the smallest value seen so far.
