## Pattern

Binary search on the answer: guess a number of days, check whether it is enough, and rule out every day on one side of it.

## Key insight

A finished item stays finished, so the total never drops from one day to the next. The days split once, into too early and enough, and one count tells you which side a day is on.

## Questions that lead there

1. Show `question`. On which days does the 3-day machine finish its items? And the 2-day machine?
2. By day 5, how many items has each machine finished? What about an item that is half made?
3. How would you find the first day with enough items, with no cleverness at all? Show `each-day`, then step through it.
4. Look at day 6. The total jumps past the order. Is that all right?
5. How many days could this try, if the only machine is slow and the order is large?
6. Can the total go down from one day to the next? Why not?
7. So where are all the days that are enough? Show `two-sides`, one stage at a time.
8. You count one day in the middle. What do you learn about the days before it, and the days after it?
9. Name a day that is surely enough, using one machine only. Which machine do you pick?
10. Show `halve-days`, then step through it. Why does `hi` stay on `mid`, while `lo` moves past it?
11. In steps two to four, the last machine isn't counted. Why is that safe?

## Traps

- **Waiting for more than the order.** Ask: "Is the order filled when the total is exactly equal to it?" Let them run `exact-hit-trap`, where this returns 16, not 12.
- **Moving hi below a day that is enough.** Ask what happens if that day was the answer. Let them run `all-equal`, where this returns 11, not 12.
- **Adding up the speeds of the machines.** Ask whether two half-made items count as one. Let them run `unsorted-mix`, where dividing the order by the total speed gives 33, not 35.
- **Keeping days in 32 bits.** Ask how large the fastest time multiplied by the order can get. Let them run `random-machines`, whose answer is far past what 32 bits hold.

## Prerequisites

- Integer division, and rounding down with it.
- Binary search on a sorted list.
