## Pattern

Sort the values, cut them into groups where the gap is too big, then refill each group's positions in order.

## Key insight

Swaps chain. Two values can change places when every gap between neighbours from one to the other, in sorted order, is within the limit. So one gap over the limit splits the values into two groups that never mix.

## Questions that lead there

1. Show `question`. Which pairs of values can trade right away?
2. The 5 and the 1 differ by 4. Can they still change places? Show `chain`, then step through it.
3. So if a chain of trades links some positions, in what orders can their values sit?
4. How would you find those groups with no cleverness at all? Show `join-pairs`, then step through it.
5. How many pairs is that for 100,000 values?
6. Put the values on a number line. If the gap from one value to the next is over the limit, can anything cross it? Show `cut`, then step through it.
7. Inside one group, which position should get the smallest value, and why? Show `refill`, then step through it.
8. What does each group need to know, besides its values?

## Traps

- **Only neighbouring positions.** Ask: "Must two values sit next to each other in the list to swap?" Let them run `neighbour-trap`.
- **Measuring from the group's first value.** Ask whether a long chain of close values can be one group, even when its two ends are far apart. Let them run `block-start-trap`, then show the picture named cut-from-first.
- **Sorting the values but not the positions.** Each value then goes straight back to where it came from. Let them run `typical`.
- **Cutting at a gap equal to the limit.** Ask what "at most the limit" says about a gap of exactly the limit. Let them run `decreasing`.

## Prerequisites

- Sorting a list of positions by the value at each position.
- Walking a sorted list and comparing each item with the one before.
- Union-find, at least as a way to join things into groups.
