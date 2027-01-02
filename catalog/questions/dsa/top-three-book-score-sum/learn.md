## Pattern

Sort, then take from one end: when only the highest few values can matter, sorting puts them side by side.

## Key insight

Swapping a book for one with a higher score always raises the total. So the best three books are the three with the highest scores, and sorting finds them.

## Questions that lead there

1. Show `question`. Which three books would you choose, and what is their total?
2. How would you be sure, with no cleverness at all? About how many choices of three would 100,000 books give?
3. Show `swap-up` up to the first three books, 40, 12 and 60. What happens to the total if we swap 12 for a higher score?
4. Step to the first swap. Which two scores stayed the same?
5. Step to the end of `swap-up`. Why is there no swap left that helps?
6. Which three scores do we need to find, then? Do the names help?
7. How could you get those three scores side by side?
8. Show `sort-and-add`, then step through it. Why is it safe to stop after three scores?
9. Two books have the same score. Are they one choice or two? Show `repeats-dropped`, then step through it.
10. Every score is negative. What changes?

## Traps

- **Dropping repeated scores.** Ask: "If three books have the same score, how many of them can you choose?" Let them run `repeated-scores`.
- **Trusting the list order.** Ask: "Do the first three books have to be the best?" Let them run `example-1`.
- **Skipping negative scores.** Ask: "How many books must you choose, even when every score is below zero?" Let them run `example-2`.
- **Adding in a 32-bit integer.** Ask: "How large can three scores be together?" Let them run `max-scores`.
- **Sorting numbers as text in JavaScript.** Ask: "Does 100 come before or after 90 if you compare them as text?" Let them run `top-at-start`.

## Prerequisites

- Sorting a list with the language's own sort, highest first.
- Adding up the first few items of a list with a loop.
