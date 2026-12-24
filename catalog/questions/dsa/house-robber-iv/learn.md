## Pattern

Binary search on the answer: name a limit, check whether it works with one greedy scan, and rule out every limit on one side of it.

## Key insight

If the robber can reach `k` houses under one limit, the same houses suit every bigger limit. So the limits split once, into those that are too small and those that work, and one check in the middle settles a whole side.

## Questions that lead there

1. Show `question`. Pick 3 houses yourself. What is the most you take from one house?
2. With no cleverness at all, how would you find the best set? Show `every-set`, then step through it.
3. How many sets are there when the row has 100,000 houses?
4. Suppose I name a limit, such as 5. Which houses may you rob now?
5. Walking from the left, should you rob the first house within the limit, or wait? Show `scan-limit`, then step through it.
6. At limit 7 the scan robs the first house, which holds more than its neighbour. Why does that cost nothing?
7. Limit 5 is too small. Which other limits do you now know about? What if limit 7 works?
8. What is the smallest limit worth checking, and the largest?
9. Which limit should you check first? Show `halve-limits`, then step through it.
10. When `mid` works, why does `high` move onto `mid` and not past it?

## Traps

- **Counting neighbours.** Ask: "Can the robber take both of two cheap houses that touch?" Let them run `adjacent-ones-trap`.
- **Taking the cheapest house first.** Ask: "What does robbing the cheapest house block?" Let them run `best-inside`, where that choice forces a 9.
- **Leaving out a house that holds exactly the limit.** Ask: "Does a house that holds the limit break it?" Let them run `example-2`.
- **Moving high past the middle.** Ask: "If this limit works, could it be the answer?" Let them run `example-4`, where dropping the middle gives 6.

## Prerequisites

- Binary search on a sorted list.
- Greedy choices, and saying why the first choice is safe.
