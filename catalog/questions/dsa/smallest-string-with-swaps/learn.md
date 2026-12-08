## Pattern

Some positions can reach one another through chains of trades. Find those groups, then decide the best letters for each group as a whole.

## Key insight

Inside a group that is connected by trades, every arrangement of its letters can be reached. So the smallest result is the group's letters in sorted order, put back into the group's positions from left to right.

## Questions that lead there

1. Take one pair. What is the best you can do with just its two letters?
2. If pair 0-1 and pair 1-2 both exist, can the letter at 0 reach position 2?
3. Which positions can end up holding the same set of letters?
4. Once you know a set of positions shares its letters, what should each position hold?
5. How would you find those sets quickly when pairs arrive one by one?

## Traps

- **Trading one pair at a time.** Ask whether a trade that looks useless now could help after another trade. Let them run `hub-trap`.
- **Sweeping the pairs once.** Ask what happens to a pair listed early if the pair that moves its letter comes later. Let them run `order-trap`.

## Prerequisites

- Grouping items that are linked, with a parent array.
- Sorting a list of letters and writing them back.
