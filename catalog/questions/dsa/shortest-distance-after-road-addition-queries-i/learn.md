## Pattern

Shortest distances on one-way roads that all lead forward: settle the cities in order, and pass each settled distance along the roads that leave it.

## Key insight

Every road goes to a higher-numbered city. So when we reach a city from the left, every road into it has been tried, and its distance is final.

## Questions that lead there

1. Show `question`. How many steps does the trip take before any road is added? And after each new one?
2. How would you get the answers with no cleverness at all? Show `all-pairs`, then step through it.
3. Which cell of that grid did we want? How much work is the whole grid for 500 cities and 500 queries?
4. Suppose we keep only the distances from city 0. A road lands on city `v`. Is it enough to lower city `v`? Show `target-only`, then step through it.
5. So where does a gain at `v` have to go next, and after that?
6. Look at which way the roads go. When you come to a city from the left, can its distance still drop?
7. What does that let you do after each new road? Show `pass`, then step through it.
8. How many roads does one pass look at?

## Traps

- **Updating only the target.** Ask: "The road's target is closer now. Which roads leave it?" Let them run `stacked-jumps`.
- **Counting the short roads after the target.** Ask: "Could an earlier road already skip part of that stretch?" Let them run `stacked-jumps`.
- **Trying the roads once in the order they were added.** Ask: "A later road brings a city closer. Was the road out of that city tried before or after?" Let them run `stacked-jumps`.
- **Recomputing every pair.** Ask how many tries that takes at the largest input. Let them run `zero-fan-max`.

## Prerequisites

- Keeping, for each city, a list of the roads that leave it.
- Working out an answer from smaller answers that are already final.
