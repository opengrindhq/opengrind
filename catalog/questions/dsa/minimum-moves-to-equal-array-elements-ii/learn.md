## Pattern

Pick one shared target so that the distances to it add up to the least. The median does it, and sorting finds the median.

## Key insight

Lift the target a little. Every number above it gets nearer and every other number gets further, all by the same amount. So only the count on each side matters. The total stops falling at the middle number of the sorted list.

## Questions that lead there

1. Show `question`. If every number must become 5, what does each one cost?
2. How would you find the best target with no cleverness at all? Show `every-line`, then step through it.
3. How many distances is that for 100,000 numbers?
4. Now take a list that is in order. Show `slide` at its start. Lift the target from the smallest number to the next. Which numbers get nearer, and which get further?
5. By how much does each one change? So what decides whether the total falls? Step through `slide`.
6. When does the total stop falling? How many numbers are on each side then?
7. The last number is far from the rest. Would moving it further away change the best target?
8. How do you find that spot when the list comes in any order? Show `walk`, then step through it.
9. What if the list has an even count, so two numbers share the middle?

## Traps

- **Moving everything to the average.** Ask: "What does one huge number do to the average?" Let them run `mean-trap`.
- **Taking the middle slot without sorting.** Ask what a number's place in the list says about its size. Let them run `unsorted-middle-trap`.
- **Forgetting the absolute value.** A number below the target still costs moves, and without it the walks cancel out. Let them run `zero-and-negatives`.
- **Adding up in 32 bits.** Ask how large the total can get with 100,000 numbers at both ends of the range. Let them run `big-two-clusters`.

## Prerequisites

- Sorting a list and reading a value by its position.
- Absolute value as a distance.
- Arguing that a small change can't lower a total.
