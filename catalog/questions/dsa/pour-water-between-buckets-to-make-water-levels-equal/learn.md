## Pattern

Binary search on the answer: guess the final level, test whether enough water arrives, and halve the range of guesses. Prefix sums over the sorted buckets make each test fast.

## Key insight

The level is hard to work out but easy to test. Water above the level, after the loss, must cover the space below it. A higher level needs more and has less to give, so one test rules out every level on one side.

## Questions that lead there

1. Show `question`. If no water were lost, where would the level end?
2. With a loss of 25 percent, can every bucket still reach that level? Show `test-average`, then step through it.
3. The high buckets gave 13. How much arrived, and how much was needed?
4. Could we just take the lost water off every bucket evenly? If the level ends lower, do the high buckets pour more or less?
5. So we can't work the level out in one go. What can we do quickly with any level someone hands us?
6. If a level is out of reach, what about every higher one? If a level works, what about every lower one?
7. Which level would you try first, and what does the result rule out? Show `close-in`, then step through it.
8. The level can be a fraction. When is it safe to stop?
9. Each test visits every bucket. What could you add up once, before the first round? Show `two-sums`, then step through it.

## Traps

- **Forgetting the loss.** Ask: "How much of the poured water reaches the other bucket?" Let them run `loss-pair`: ignoring the loss gives 6, and the answer is about 4.67.
- **Using the loss as the share that arrives.** A loss of 25 means 75 percent arrives. A loss of 50 hides the mistake, so let them run `example-4`.
- **Taking one leak off the average.** At a lower level the high buckets pour more, so more leaks. Let them run `example-4`.
- **Trying only whole-number levels.** Let them run `example-1`: the answer is about 5.33, not 5.
- **Stopping after a few rounds.** Ask how wide the range still is after six. Let them run `example-4`.

## Prerequisites

- Percentages and decimal numbers.
- Binary search on a sorted list.
- Sorting a list and adding up totals along it.
