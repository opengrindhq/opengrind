## Pattern

Count by place value: work out each column of binary digits with a division, instead of visiting every number.

## Key insight

Counting up from 0, the column worth p is p zeros, then p ones, over and over. So its ones come from the whole repeats that fit, plus whatever part of the leftover gets past the zeros.

## Questions that lead there

1. Show `question`. How would you find the total with no cleverness at all? Show `count-each`, then step through it.
2. How many steps is that when n is a billion?
3. Look down the column worth 1, then the column worth 2. What do the digits do as you go down?
4. In the column worth p, how many zeros come in a row, and then how many ones? How long is one repeat?
5. Why does it help to put 0 on top? How many rows are there then?
6. How many whole repeats fit in those rows, and how many ones do they hold? Show `by-column` and step to the column worth 2.
7. Some rows are left over. How do they begin, and when does the leftover hold any ones?
8. In the column worth 8 no whole repeat fits. Where do its ones come from? Step to the end.
9. Which column is the last one worth looking at?

## Traps

- **Dropping the leftover.** Ask: "Which column holds the 1 of the number 2, and is that row in a whole repeat?" Let them run `two`, then show the picture of the wrong idea and step through it.
- **Taking away zeros that aren't there.** The leftover may be shorter than the run of zeros, so the ones in it can't go below zero. Ask what 1 leftover row minus 4 zeros means. Let them run `sixteen`.
- **Dividing n instead of n + 1.** Ask how many rows there are from 0 to n. Let them run `example-2`.
- **Forgetting the remainder.** Ask how large the total gets. Let them run `overflow`.

## Prerequisites

- Binary form: which powers of two add up to a number.
- Integer division and remainder.
