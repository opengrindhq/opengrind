## Pattern

Solve the problem in reverse. Undo the presses from the target, where each undo has only one sensible choice.

## Key insight

Going forward, each press has two choices, so the search tree grows fast. Going backwards, an odd target can only have come from adding one, and an even target can only sensibly have come from halving. Once the target is no bigger than the start, the rest is subtraction.

## Questions that lead there

1. Going forward, how many choices does each press give you? How does that grow?
2. Which press could have produced an odd number? Which could have produced an even one?
3. Going backwards, does halving an even target ever do worse than adding one to it? Why?
4. When should you stop going backwards, and what do you do then?
5. What is the largest number of backward steps you can take, for a target of one billion?

## Traps

- **Odd targets.** Ask: "Could an odd number have come from halving? What about subtracting one?" Let them run `odd-target-needs-up`.
- **Stopping too early.** Ask: "What is left to do once the target drops below the start?" Let them run `overshoot-below-start`.
- **Searching every value.** Ask: "How many numbers would a search visit when the target is a billion?" Let them run `max-to-one` and time it.

## Prerequisites

- Division and remainder on whole numbers.
- Breadth-first search, to see why the forward search is correct but slow.
