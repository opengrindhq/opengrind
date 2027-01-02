## Pattern

Sort once by a ratio, found by comparing two neighbours. This is a greedy order proved by an exchange argument.

## Key insight

Swapping two neighbours changes only what each deals while waiting for the other. Enemy `a` goes before `b` when `attacks[a] × damage[b]` is smaller than `attacks[b] × damage[a]`, so sort by attacks ÷ damage, smallest first.

## Questions that lead there

1. Show `question`. How many hits does enemy 1 need, with 7 health and hits of 4?
2. An enemy dies at second 5. In how many seconds did it hurt Bob?
3. Could it help Bob to switch enemies before the first one is dead?
4. So what is left to choose? Show `every-order`, then step through it. What do the blue cells cost him?
5. Order 0, 1, 2 kills the biggest hitter first. Order 2, 1, 0 kills the quickest first. Do either of them win?
6. How many orders do ten enemies have?
7. Show `swap-two` with one order. Which cells would stay the same if you swapped the two enemies?
8. Show the other order. Does anyone before or after this pair notice the swap?
9. Which two products do you compare? Can you turn that into one number for each enemy? Now show the last stage.
10. Show `sorted-walk`, then step through it. Why can no swap help at the end?

## Traps

- **Killing the quickest enemy first.** Ask what the other enemy deals in the meantime. Let them run `quickest-kill-trap`.
- **Killing the biggest hitter first.** Ask how long everyone else has to wait for it. Let them run `example-4`.
- **Rounding the attacks down.** Ask how many hits of 3 it takes to remove 10 health. Let them run `example-3`.
- **Counting an enemy's damage only while it is being hit.** Ask what the waiting enemies do each second. Let them run `example-1`.

## Prerequisites

- Sorting with a custom comparison.
- Dividing integers and rounding up.
- Keeping a running total.
