## Pattern

Greedy by soonest deadline. Each day has room for one apple, so give it to the batch with the least time to wait.

## Key insight

An apple that rots later is good on every later day that a sooner one is. So eating the one that rots soonest today never costs anything: in any plan, the two can swap days.

## Questions that lead there

1. Show `question`. On day 2, which batches could you eat from?
2. Does it matter which apple of a batch you eat? So what is the real choice each day?
3. Would you eat the freshest first? Show `newest`, then step through it. Which day was the mistake?
4. Would eating the oldest first fix it? Look at day 4: which batch has the least time left?
5. Say a plan eats the apple that rots later first. Show `swap` up to some plan. What happens if the two trade days?
6. Show the swap. Why is the apple that rots later still good on the other one's day?
7. So what is the rule for each day? Show `walk`, then step through it.
8. On day 5 the tree has stopped growing. Why does the walk go on, and when can it stop?
9. With thousands of batches, how do you find the one that rots soonest without reading them all?
10. If the front batch is still good, what do you know about the ones behind it?

## Traps

- **Eating the newest batch first.** Ask which of the two batches would still be good tomorrow. Let them run `newest-first-trap`.
- **Eating the oldest batch first.** The oldest batch may keep for longer than a new one. Let them run `example-1`.
- **Stopping when the tree does.** Ask what happens to the good apples left after the last growing day. Let them run `one-batch-several-days`.
- **Eating on the rot day.** An apple that rots on day 2 can't be eaten on day 2. Let them run `example-3`.
- **Throwing away only one rotten batch a day.** Several batches can rot on the same day. Let them run `falling-shelf`.
- **Stopping at the first day with nothing to eat.** More apples may grow later. Let them run `gap-in-growth`.

## Prerequisites

- A heap, and what adding and removing an item costs.
- Walking through days one at a time and keeping what is left between them.
- Saying why a greedy step is safe, at least informally.
