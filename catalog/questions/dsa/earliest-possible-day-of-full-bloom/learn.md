## Pattern

Sort by the one thing that makes waiting costly, then walk the sorted list with a running total. A swap of two neighbours shows that the order is right.

## Key insight

The planting days add up to the same total in any order. Whichever seed goes last blooms on that total plus its own growth. So the seeds that grow longest go first, and the quick growers wait.

## Questions that lead there

1. Show `question`. Pick any order. On which day does the first seed in it bloom, and the second?
2. What can happen on the same day, and what can't?
3. How would you find the best order with no cleverness at all? How many orders do 10 seeds have?
4. Suppose the slow planters go first. Show `slow-planters-first`, then step through it. Which seed made the garden late?
5. Does the order change how many days all the planting takes? Then what decides when the last seed blooms?
6. Take two seeds that are planted one after the other. Show `swap-two` with the shorter grower first. What happens if they change places?
7. Now show the swapped order. Did any seed outside the pair have to move?
8. What order do you reach when no such swap is left?
9. Show `long-growers-first`, then step through it. Why is the answer not the bloom day of the last seed?
10. Could it help to plant half of one seed, switch to another, and come back?

## Traps

- **Planting the slow planters first.** Ask how long the other seeds wait, and which of them can least afford to. Let them run `trap-plant-first`.
- **Planting the quick planters first.** It sounds like it gets more seeds growing sooner. Ask what it does to a slow planter that also grows for long. Let them run `falling-pairs`.
- **Adding all the planting days to the longest growth.** Ask when the longest grower was planted. Let them run `three-seeds`.
- **Returning the bloom day of the last seed.** Ask whether an earlier seed can still be growing by then. Let them run `four-short-seeds`.
- **Leaving out the seed's own planting days.** Ask on which day the seed starts to grow. Let them run `lone-seed`.

## Prerequisites

- Sorting a list of positions by a value stored elsewhere.
- Keeping a running total and a running maximum in one pass.
- Saying why a greedy choice is safe, at least informally.
