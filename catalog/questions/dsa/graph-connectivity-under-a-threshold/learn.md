## Pattern

Union-find where items are linked by something they share. Join each item to the shared thing, here a divisor, and never compare two items.

## Key insight

Two cities have a road only when both are multiples of some z above the threshold. City z is one of those multiples. So joining z to each of its multiples builds the same groups as all the roads.

## Questions that lead there

1. Show `question`. Which cities have no road at all, and why?
2. Could you answer a query by looking only at its two cities? Show `direct-only`, then step through it.
3. Stop at the last query. Which city sits between 8 and 9, and what does it share with each?
4. So we need whole groups. How many pairs would you test for 10,000 cities?
5. Take the divisor 3. Which cities does it put together, and which of them could the others all be joined to?
6. Show `multiples`, then step through it. Why is it enough to join each multiple to z?
7. Stop where 12 is joined for the second time. What happens to the group of 3 and the group of 4?
8. How do you store groups that keep merging? Show `roots`, then step through it. Ask why the root of 12 moves, and not 12.
9. How do you answer a query now? Show `answers`, then step through it.
10. Roughly how many joins are there for 10,000 cities when every divisor counts?

## Traps

- **Checking only the two cities in the query.** Ask whether two cities can be linked with no road between them. Let them run `chain-through-fifteen`.
- **Starting z at the threshold.** Ask whether a divisor equal to the threshold counts. Let them run `half-threshold-pair`.
- **Pointing the city instead of its root.** Ask what happens to the rest of the group when only one city moves. Let them run `chain-through-fifteen`.
- **Leaving out the divisor 1.** Ask which cities 1 divides, and when it is allowed. Let them run `two-cities-open`.

## Prerequisites

- Divisors and multiples.
- Graphs, and what it means for two nodes to be connected.
- Groups kept with parents and roots.
