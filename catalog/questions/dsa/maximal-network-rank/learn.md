## Pattern

Count one quantity per item, then combine the counts for pairs and correct for the one overlap that a pair can have.

## Key insight

A pair's rank is the roads at one city plus the roads at the other, minus the road shared by the two, if there is one. The counts can be found once, so there is no need to scan the road list for each pair.

## Questions that lead there

1. If two cities share a road, how many times does adding their counts count it?
2. Can you know how many roads a city has without looking at any other city?
3. Once you have every city's count, what does one pair cost to evaluate?
4. How do you tell quickly whether a pair of cities is joined?
5. Could the best pair be found by looking only at the busiest cities? Why or why not?

## Traps

- **Adding the two counts for a joined pair.** Ask how many times the shared road is counted. Let them run `trap-double-count`.
- **Taking only the two busiest cities.** Ask whether the best pair must be the two busiest cities. Let them run `trap-top-two`.

## Prerequisites

- Counting with an array or a map.
- Sets of pairs and how to look them up.
