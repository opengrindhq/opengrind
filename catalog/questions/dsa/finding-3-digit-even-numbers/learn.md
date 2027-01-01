## Pattern

Counting digits, then testing every possible answer against the counts.

## Key insight

There are only 450 even three-digit numbers. The list can build one exactly when it has enough copies of every digit the number needs.

## Questions that lead there

1. Show `question`. Which digits can go in the first place, and which in the last?
2. How would you find every number with no cleverness at all? Show `every-triple`, then step through it.
3. Why did 880 and 808 each come up twice?
4. With 100 digits there are 970,200 picks. How many different even three-digit numbers are there at most?
5. So what could we loop over instead of the picks?
6. Take one such number, 800. What would you ask the list `[8, 8, 0]` about it?
7. Is it enough that each digit appears? What about 888?
8. What do we need to know about the list to refuse both? Show `count-check`, which starts with the list's counts.
9. Step on through `count-check`. Which column makes each number fail? Why do 808 and 880 both fit?
10. Why do the answers need no sorting at the end?

## Traps

- **Checking only that a digit appears.** Ask how many 0s the number 800 needs. Let them run `repeat-trap`.
- **Starting the candidates at 0.** Then 12 is tested as 0, 1, 2 and kept. Let them run `zero-in-middle`.
- **Using one position twice when picking positions.** Then a single 2 builds 222. Let them run `example-1`.
- **Keeping the picks in a list instead of a set.** The two 1s make 112 twice. Let them run `example-1`.
- **Forgetting to sort after trying the picks.** The 6 comes before the 4 in the list, so 600 comes out first. Let them run `example-2`.

## Prerequisites

- Arrays, and counting with an array of ten numbers.
- Splitting a number into its digits with division and remainder.
