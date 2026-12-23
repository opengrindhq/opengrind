## Pattern

Greedy: judge each night on its own, and hold a share only when the price rises.

## Key insight

Holding a share over a night earns that night's change in price. So any plan earns the sum of the changes it holds through, and the best plan holds through every rise and no fall.

## Questions that lead there

1. Show `question`. What may you do on one day, and how many shares can you hold?
2. How would you find the best profit with no cleverness at all? Show `every-plan`, then step through it.
3. What happens to that tree with each extra day? Could it handle 30,000 days?
4. Show `long-trade`, the prices only. Which single trade earns the most? Now show it.
5. The price falls while we hold that share. What could we do instead? Now show the two climbs.
6. What if we sell and buy back on the same day, halfway up a climb? Now show one night at a time.
7. So what does holding a share over one night earn? Does it matter what we did before?
8. Which nights would you hold through? Show `daily-rises`, then step through it.
9. Could any plan earn more than that total?

## Traps

- **Looking for one best trade.** Ask: "What if the price climbs, falls, then climbs again?" Let them run `two-swings`.
- **Stopping at the first fall.** Ask: "After a fall, can you still buy?" Let them run `stop-trap`.
- **Thinking a long climb must be one trade.** Ask what selling and buying back on the same day costs. Let them run `rising`: one trade and five daily ones both earn 7.
- **Missing the last climb.** Code that sells only when the price falls never sells at the end. Let them run `early-dip`.

## Prerequisites

- Arrays and a single pass over them.
- Saying why a greedy step is safe, at least informally.
