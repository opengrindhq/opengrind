## Pattern

Keep only the earlier items that can still change an answer, and merge runs as they are covered.

## Key insight

When today's price is at least as high as an earlier run's price, that whole run is covered, and its span can be added to today's. The covered days never matter again, so each day is handled once.

## Questions that lead there

1. Which earlier days can change today's span? Are they always the most recent few?
2. If yesterday's price is at most today's, what do you know about the days before yesterday?
3. Can you reuse what you already counted for an earlier day, instead of counting again?
4. What do you need to remember about each run you have not yet covered?
5. After you handle today, which runs are still worth keeping, and in what order?
6. How many times can any one day be added to a span?

## Traps

- **Comparing with yesterday only.** Ask what happens to the days before yesterday's run. Let them run `chain-breaks-yesterday-only`.
- **Equal prices.** Ask whether a price equal to today's price keeps the run going. Let them run `ties-break-streak`.
- **Counting from the start every time.** Ask how many days a call looks at when prices keep rising. Let them run `rising-big` and count the steps it takes.

## Prerequisites

- Stacks: push, pop, and the top element.
- Amortized reasoning: why each item is pushed once and popped at most once.
