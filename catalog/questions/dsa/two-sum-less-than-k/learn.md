## Pattern

Two pointers from opposite ends of a sorted list, where each total safely finishes one number.

## Key insight

In sorted order, a total below the limit is the largest the small number can still make. A total at or above the limit is the smallest the large number can still make. Either way, one number is finished.

## Questions that lead there

1. Show `question`. Which totals count, and which one do we want?
2. How would you find it with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs is that for 100 numbers? What does each total settle?
4. Put the list in order and add the smallest and the largest. Show `walk-in` at its start.
5. That total is too big. Could the largest number fit with any other partner? Step once.
6. Now a total fits. Could the small number do better with any other partner? Step again.
7. So which end moves in each case? Step through the rest of `walk-in`.
8. If a later total also fits, is it always better? Show `smaller-later`, then step through it.
9. When the ends meet, what has happened to every pair?

## Traps

- **Stopping at the first total that fits.** Ask whether a later pair could give more. Let them run `first-fit-trap`.
- **Counting a total equal to the limit.** Ask: "The total must be below the limit. Does exactly equal count?" Let them run `sum-equals-k`.
- **Letting the ends land on the same number.** That pairs a number with itself. Let them run `one-number`.
- **Starting the best at zero.** Ask what comes back when nothing fits. Let them run `example-2`.
- **Forgetting to sort.** Ask what makes the large end the largest partner. Let them run `example-4`.

## Prerequisites

- Sorting a list of numbers.
- Keeping a best value while going through a list.
