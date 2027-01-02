## Pattern

Shortest distance for every pair: a breadth-first search from each house, then a formula that the shape of the street allows.

## Key insight

A shortest trip crosses the extra street once or not at all. So each pair has three trips to compare: walk the row, reach `x` first, or reach `y` first.

## Questions that lead there

1. Show `question`. Without the extra street, how far apart are houses 1 and 6? And with it?
2. If you knew nothing about the shape of the streets, how would you find the steps from one house to all the others?
3. Show `search`, then step through it. Why is a house's first visit by its fewest steps?
4. Why does each house reached add 1, and not 2?
5. What does this cost for `n` houses? Is there anything about a row that makes the search more than we need?
6. Could a shortest trip ever cross the extra street twice?
7. Show `trips` up to the pair. Which different trips go from house 1 to house 5? Show each one after they say it.
8. How do you write the number of steps of each trip with `a`, `b`, `x` and `y`?
9. Show `measure`, then step through it. Which pairs does the extra street really shorten? Why add 2 here?

## Traps

- **Trying only the trip that reaches x first.** It looks fine while x is the lower house. Let them run `reversed-short`, and ask what that trip does from house 1.
- **Adding 1 for each pair in the formula.** The loop meets each pair once, so every count comes out half. Let them run `example-1`.
- **Forgetting the step that crosses the street.** Houses x and y then look zero steps apart. Let them run `example-1`.
- **Leaving out the absolute values.** A house can be on either side of x or y, and a negative distance wins the minimum. Let them run `example-2`.
- **Using the number of steps as the position.** The first place in the list is for one step, so subtract 1. Let them run `example-3`.

## Prerequisites

- Lists and nested loops.
- Absolute value as the distance between two places on a line.
- For the first approach, breadth-first search on a graph.
