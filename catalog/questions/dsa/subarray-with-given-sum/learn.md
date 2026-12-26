## Pattern

A running total from the front of the list, and a map from each total to the position where a run right after it starts.

## Key insight

A run's sum is the running total at its end minus the running total just before it. So a run ending here adds up to the target exactly when an earlier total equals the current total minus the target. A map finds that total in one step.

## Questions that lead there

1. Show `question`. Can you find a run that adds up to 9? Is there another?
2. How would you find one with no cleverness? Show `every-run`, then step through it.
3. How many runs is that for 100,000 values?
4. In that picture, row 1 went above 5 and then came back to it. What kind of value makes that happen?
5. Keep one total from the front of 3, -3, 9, -1. What is it after each value?
6. The total at the end is 8, and before the -3 it was 3. What does the run -3, 9, -1 add up to?
7. So if the total now is 8 and the target is 5, what must the total have been before a run that works?
8. How could you know whether that total came up, and where, without looking back? Show `running-totals`, then step through it.
9. Why does the table start with total 0 at position 0?
10. With a target of zero, which total do you look for? What if you had already stored the current one?
11. Would a sliding window work instead? Show `window`, then step through it.

## Traps

- **Shrinking a window when its sum is too big.** Ask: "Could a value still to come bring the sum back down?" Let them run `negatives-overshoot`, then step through the sliding window picture.
- **Storing the current total before looking it up.** Ask: "With a target of zero, what does the lookup find?" Let them run `zero-target-no-match`.
- **Leaving total 0 out of the table at the start.** Ask which total comes just before a run from the front. Let them run `whole-array`.
- **Start off by one.** The run starts at the position after the total it needs. Let them run `example-1`.

## Prerequisites

- Arrays and a single pass over them.
- A hash map from a key to a position.
