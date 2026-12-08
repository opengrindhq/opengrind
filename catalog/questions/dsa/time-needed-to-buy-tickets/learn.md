## Pattern

Follow one person through the queue, then count how many purchases happen before they finish.

## Key insight

Person `k` finishes on their last purchase. Before that, the queue turns over many times, but each round everyone still in line buys one ticket. Person `k` never has to wait more than `tickets[k]` rounds, so nobody at or before `k` can buy more than `tickets[k]` tickets in that time. Anyone behind `k` loses one slot: they cannot buy their final ticket before `k` has bought the last one. So their count is capped at `tickets[k] - 1`. Add the capped counts.

## Questions that lead there

1. How many times does person `k` come to the front before the last ticket?
2. In that many rounds, how many tickets can someone in front of `k` buy at most?
3. Someone behind `k` is one place further back each round. Why is their count one smaller?
4. What happens to someone who wants fewer tickets than `k` does?
5. Add the capped counts. Does the same sum work when `k` is at the front?

## Traps

- **Counting people behind the target as if they finish first.** Ask: "Who buys the last ticket, and can someone behind them still be buying?" Let them run `after-k-trap`.
- **Counting only the people up to the target.** Ask: "While the target person is still buying, can anyone behind them buy too? And does someone in front who wants more tickets finish first?" Let them run `ahead-finish-trap` and `heavy-ahead`.
- **Forgetting people with fewer tickets.** Ask: "What does a person with one ticket contribute?" Let them run `heavy-front`.

## Prerequisites

- Summing with a condition on the index.
- Following a queue through a few rounds by hand.
