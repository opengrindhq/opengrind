## Pattern

The answer is a number of minutes, and it is easy to check whether a given number of minutes is enough. Search over the possible answers instead of building the schedule.

## Key insight

If a time is enough, every longer time is enough too. So the answers that work form a range that starts at the smallest one. Searching for where that range starts finds the answer, and each check only needs to count the cars that fit in the time.

## Questions that lead there

1. Suppose you fix the minutes. For one mechanic, how many cars can it finish within that time?
2. Does the total cars done only grow as the minutes grow?
3. Given that, how would you find the smallest minute count that covers every car?
4. Which values could the answer take? What is the smallest and the largest that could ever be needed?
5. Do the ranks need to be checked one by one, or can equal ranks be counted together?

## Traps

- **Giving every car to the fastest mechanic.** Ask: "Could two mechanics finish sooner than one?" Let them run `split-beats-best`.
- **Splitting the cars evenly.** Ask: "Should a rank 100 mechanic get as many cars as a rank 1 mechanic?" Let them run `split-with-slow-mechanic`.
- **Keeping minutes in a 32-bit integer.** Ask how large the answer can get. Let them run `lone-mechanic-max`.

## Prerequisites

- Integer division and square roots.
- Searching over a range of possible answers, one halving at a time.
- Why a monotone check, one that only turns from false to true, makes such a search valid.
