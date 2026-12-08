## Try every plan

On each day you either do nothing, or make the one move that fits what you hold: buy if you hold nothing, sell if you hold a share. Try both branches on every day and keep the best total. Each day doubles the number of plans, so time is O(2^n) and space is O(n) for the recursion.

## Add up every rise between neighbouring days

Look at each pair of neighbouring days. The gain between them is the price rise, or nothing if the price fell. Add up all the positive gains.

This is the same as the best plan. A trade that buys on one day and sells several rising days later earns exactly the sum of the gains in between, so splitting it into day-to-day trades loses nothing. Falls are simply never bought into.

Walk through `[4, 2, 6, 5, 9]`:

| Day pair | Change | Taken? | Running total |
|---|---|---|---|
| 4 → 2 | -2 | no | 0 |
| 2 → 6 | +4 | yes | 4 |
| 6 → 5 | -1 | no | 4 |
| 5 → 9 | +4 | yes | 8 |

The total is 8. Time is O(n) for one pass, and space is O(1).
