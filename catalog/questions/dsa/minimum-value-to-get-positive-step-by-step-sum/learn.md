## Pattern

A running total over one pass (a prefix sum), keeping the lowest value it reaches.

## Key insight

One more in the start makes every total one more. So walk once from 0 and find the lowest total. The start is the gap from there up to 1: `1 - lowest`. `lowest` begins at 0, because the start itself must be at least 1.

## Questions that lead there

1. Show `question`. If you start at 1, what are the first two totals? Does that start work?
2. How could you find the answer with no clever idea at all? Show `try-starts`, and step through the first two rows.
3. Step to the end. Compare a row with the row above it. What changed in each column?
4. So do you need a new walk for each start? What would a walk from 0 tell you?
5. Which of its totals is the hardest to lift up to 1?
6. Show `gap`, and step to the second number. How big must the start be now?
7. Step once more. The total moved, so why does the green gap stay the same?
8. Step to the end. Why is a start one smaller not enough?
9. What if the total never sinks below 0? What should `lowest` be before the first number? Show `start-skipped`.
10. Could you just use the smallest number in the list? Show `smallest-number`, then step through it.

## Traps

- **Leaving out the starting point.** A list that only goes up still needs a start of 1. Let them run `floor-trap`, or `rising`.
- **Using the smallest number.** Ask what the total is just before that number arrives. Let them run `min-element-trap`.
- **Using only the final sum.** Ask whether the end is always the lowest point. Let them run `example-1`: it ends at 1 but sinks to -3 on the way.

## Prerequisites

- Arrays and a single pass over them.
- Adding positive and negative integers.
- Keeping the lowest value so far in a loop.
