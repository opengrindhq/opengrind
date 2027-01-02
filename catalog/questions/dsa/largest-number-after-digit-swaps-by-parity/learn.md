## Pattern

Split the digits into an even group and an odd group, sort each from largest to smallest, and refill the slots from the left.

## Key insight

A swap never changes the parity of a slot, and inside one parity any order can be reached. The leftmost slot counts most. So each slot takes the largest digit its own group still has.

## Questions that lead there

1. Show `question`. Can the 7 ever reach the front? Which digits can?
2. How would you be sure of the largest number, with no cleverness at all? How many numbers can the swaps make from 2718?
3. Nine digits all have the same parity. In how many ways can they be lined up? Why are some of those the same number?
4. Write down the parity of each slot. Which swap could change that pattern?
5. Two even digits stand far apart. Can they still trade places? So which orders of the even digits can you reach?
6. Two numbers have the same length. Which slot decides which one is larger?
7. What should the front slot of 2718 hold? Show `fill-slots`, then step through it. Before each step, ask which group the slot takes from and which rows go.
8. Does taking the 8 early ever hurt a later slot?
9. Could one pass of swapping neighbours do the same? Show `one-pass`, then step through it.
10. Which part of the work costs the most, and what do the groups hold?

## Traps

- **Sorting all the digits together.** Ask: "Which slots of 2718 may hold an odd digit?" Let them run `two-even-two-odd`: it gives 8721, not 8712.
- **Grouping by the slot's place, not by the digit.** Ask: "Is it the place that is even, or the digit in it?" Let them run `two-even-two-odd`.
- **Stopping after one pass over neighbours.** Ask: "How far left did the 8 move?" Let them run `one-pass-trap`.
- **Sorting a group from smallest to largest.** Ask: "Which digit of the group comes out first?" Let them run `one-even-digit`: it gives 5790 back.
- **Forgetting that 0 is even.** Ask: "Which group does the 0 join?" Let them run `zeros-among-odds`.

## Prerequisites

- Taking a number apart into digits and building it again, with `result * 10 + digit`.
- Telling odd from even with the remainder by 2.
- Sorting a list from largest to smallest.
