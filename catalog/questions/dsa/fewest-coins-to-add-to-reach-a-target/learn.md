## Pattern

A greedy walk over the coins from smallest to largest, keeping only how far they reach without a gap.

## Key insight

If every amount from 1 up to `reach` can be made, a coin no bigger than `reach + 1` grows the reach by its worth. A bigger coin leaves `reach + 1` missing. So use the next coin when it is small enough. Otherwise add a coin worth `reach + 1`, which grows the reach the most.

## Questions that lead there

1. Show `question`. Which amounts from 1 to 6 can these two coins already make?
2. When we put one more coin in, which new amounts appear?
3. How would you find a coin worth adding, with no cleverness at all? Show `every-sum`, then step through it.
4. How much work is that for 100,000 coins and a target of 100,000?
5. What do we know about every amount below the first missing one? So what is the least we need to remember?
6. Say amounts 1 to 3 can be made. What does adding a 2 do? A 4? A 5? Show `one-more`, one row at a time.
7. So when does a given coin help? In what order should we look at the coins?
8. Show `reach`, then step through it. Before each step, ask whether the next given coin is small enough.
9. Why must we add a coin when the next one is bigger than the missing amount?
10. What happens to the reach each time we add one? How many can we ever need for a target of 100,000?

## Traps

- **Refusing a coin equal to `reach + 1`.** Ask: "A coin is worth exactly the missing amount. Must you still add one?" Let them run `exact-step-trap`.
- **Skipping the sort.** Ask: "Could a smaller coin be waiting behind this big one?" Let them run `descending`.
- **Running out of coins.** Ask: "Both coins are used and 8 is still missing. What does your code read next?" Let them run `coins-run-out`.

## Prerequisites

- Sums of some of the numbers in a list, each used at most once.
- Sorting a list and walking over it once.
