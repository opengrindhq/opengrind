## Pattern

Count two sorted lists instead of checking every pair, then subtract.

## Key insight

A flower is in bloom on day `t` exactly when it has started by day `t` and has not ended before day `t`. Every flower that ended before `t` has also started before `t`, so the flowers in bloom are the flowers started by `t`, minus the flowers that ended before `t`. Each of those counts is a position in a sorted list, so every person costs a search, not a scan of all the flowers.

## Questions that lead there

1. How many flowers would one scan check, with 50,000 flowers and 50,000 people?
2. Take one flower `[s, e]` and a day `t`. When is the flower in bloom on day `t`?
3. Can a flower end before day `t` and yet not have started before `t`?
4. So how many flowers have started by day `t`, and how many have ended before it? Can you get both from a sorted list?
5. Where does day `t` fall in each sorted list, and what does that position count?

## Traps

- **Treating the last day as outside the bloom.** Ask: "On the day a flower ends, is it still in bloom?" Let them run `end-day-trap`.
- **Treating the first day as outside the bloom.** Ask: "On the day a flower starts, is it in bloom?" Let them run `start-day-trap`.

## Prerequisites

- Sorting a list of numbers.
- Searching a sorted list for the first or last position of a value.
- Counting with subtraction, when one set is contained in another.
