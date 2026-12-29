## Pattern

Sort once, then walk inward from both ends, collecting what each pair gives in a set.

## Key insight

Taking out the smallest and largest values leaves the rest in order. So in a sorted row, every round is simply the next two ends. Two averages are equal exactly when the pair sums are equal.

## Questions that lead there

1. Show `question`. Which two values leave first, and what is their average?
2. How would you play every round, with no cleverness at all? Show `rounds`, then step through it.
3. In round two the average came up again. What should happen to the count, and what could you store to notice it?
4. How many values does each scan read, and how many scans are there?
5. Each scan starts over. What could you do to the row once, so that no round has to search?
6. After the two ends are gone, is what's left still in order? Where are its smallest and largest values?
7. Show `ends`, then step through it. Which positions does round `i` read?
8. When are the averages of two pairs equal? Do you need to divide at all?

## Traps

- **Pairing the list as given.** Ask: "Did those two values really leave in the same round?" Let them run `pair-trap`.
- **Halving with whole-number division.** Ask what half of 3 is, and what half of 2 is. Let them run `odd-sums-trap`.
- **Stopping one pair early.** The middle pair counts too. Ask how many rounds two values need. Let them run `example-3`.

## Prerequisites

- Sorting a list, and what it costs.
- A set, which keeps each value once.
