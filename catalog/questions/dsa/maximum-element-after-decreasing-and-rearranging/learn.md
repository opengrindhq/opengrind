## Pattern

Sort first, then a greedy walk: each value becomes the highest it can, worked out from the top alone.

## Key insight

The top is what the last value became, and the limit is one more than the top. Each value becomes the smaller of itself and the limit. Small values can take only the low heights, so they go first. A higher top never hurts, because it only raises the limit of the next value.

## Questions that lead there

1. Show `question`. What must the first value become?
2. Keep the order given. What two things stop the next value from being higher?
3. Show `as-given`, then step through it. At which place did the top not rise, and why?
4. With 10 values, how many orders could you try?
5. Which values can take only the low heights? Where should they go?
6. Show `climb`, then step through it. What is the only number we carry from one value to the next?
7. Could it ever help to make a value lower than it has to be?
8. To reach 3, how many values must be at least 2? How many must be at least 3?
9. Show `too-few`, then step through it. Why does it stop at 2 when there are four values?

## Traps

- **Capping the largest value at the length.** Ask how many of the values can be more than 1. Show the picture too-few, then let them run `ones-and-one-big`.
- **Measuring from the old value.** Ask what the third value stands next to once the second has been lowered. Show the picture old-value, then let them run `trap-neighbor`.
- **Walking without sorting.** Ask what a 1 does when it comes second. Let them run `example-1`: this returns 3, not 4.
- **Starting the top at 1.** Ask what a single 7 has to become. Let them run `example-3`: this returns 2, not 1.

## Prerequisites

- Sorting a list and reading it in order.
- Taking the smaller of two numbers as a limit.
