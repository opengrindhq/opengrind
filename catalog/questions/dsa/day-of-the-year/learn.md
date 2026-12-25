## Pattern

Simulation on a fixed list: add up the whole parts that come before the target, then the piece of the target's own part.

## Key insight

Every month before the date's month is over, so all its days count. The date's own month gives only its day. Only February changes length. A year that divides by 4 is a leap year, except a century year (one that ends in 00), which must divide by 400.

## Questions that lead there

1. Show `question`. How would you find the number with no trick at all? How many steps could that take?
2. While you count day by day through March, what do you already know about how the count will end?
3. So what can you add in one go? Which months can you add like that, and which one can't you?
4. Which month's length depends on the year?
5. When is a year a leap year? Is one question about the year enough? Show `february`, then step through it.
6. What does the date's own month add? Show `walk`, then step through it.
7. Could any day be missed, or counted twice? Where is every day up to the date?
8. What happens for a date in January?
9. What if the leap rule stops at its first question? Show `too-many-days`, then step through it.

## Traps

- **Every fourth year.** Ask: "Was 1900 a leap year?" Let them run `century-not-leap`.
- **February always 28 days.** Ask: "How many days did February have in 2000?" Let them run `leap-century`.
- **One month too many.** Ask: "Which months are over on January 1?" Let them run `first-day`.

## Prerequisites

- Reading part of a string as a number.
- A list, and a loop over its first few items.
- The remainder of a division, to test whether one number divides by another.
