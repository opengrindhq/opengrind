## Pattern

Count each item once, then combine two counts for a pair and correct for what both counts include.

## Key insight

A pair's rank is the roads at one city plus the roads at the other, minus one if a road joins them. That road is the only one that can be in both counts.

## Questions that lead there

1. Show `question`. Which roads touch city 1 or city 0? How many is that?
2. How would you find the best pair with no cleverness at all? Show `reread`, then step through it.
3. What work does each new pair repeat?
4. Does the number of roads at city 1 depend on which city it is paired with?
5. So add the two counts for cities 1 and 0. Show `shared-road` up to the second city's roads. The sum is 5, but how many different roads do you see?
6. Now show the shared road. Can two cities ever have more than one road in both counts?
7. What two facts do you need from the road list, and how many times must you read it? Show `count-roads`, then step through it.
8. How do you make sure `[4, 2]` and `[2, 4]` are found as the same pair?
9. What does one pair cost now? Show `add-counts`, then step through it.
10. Cities 0 and 4 both have two roads. Why does only one of them reach the best rank with city 1?

## Traps

- **Adding the two counts and stopping.** Ask how many times the road between the two cities was counted. Let them run `trap-double-count`.
- **Taking only the two busiest cities.** Ask what happens when two cities tie for second. Let them run `trap-top-two`.
- **Looking up a joined pair in one order only.** Ask what happens when a road is written with the larger city first. Let them run `reversed-roads-joined`.

## Prerequisites

- Counting into an array.
- Hash sets, and looking up a pair in one.
