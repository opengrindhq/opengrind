## Pattern

Two heaps, one for the candidates at each end of the line, refilled from the workers waiting between them.

## Key insight

A hire changes only one group: it loses one worker, and the next one waiting on that side joins. So keep both groups in heaps and repair the one that changed. A worker joins one group only, so once nobody waits, the two groups hold everyone left exactly once.

## Questions that lead there

1. Show `question`. In the first session, which workers can be hired?
2. Can we just take the `k` cheapest workers? Try one hire, one candidate at each end, and costs 5, 9, 1, 9, 5.
3. How would you play it out directly? How many costs would you read again in every session?
4. Show `sessions` at its start. After a hire from the left group, what changes in the left group? What changes in the right group?
5. Step through `sessions`. In session 3, why isn't the worker who asks 4 hired?
6. What does each group have to tell us quickly, and what keeps the smallest item in front?
7. When the two fronts ask the same, who stands earlier in the line, and why is it always the same side?
8. What happens to the groups once nobody is waiting? Step to session 4.
9. What goes wrong if nobody takes the empty place? Show `no-refill`, then step through it.
10. Four workers, three candidates at each end: how could someone be hired twice? Show `hired-twice`, then step through it.
11. How often can one worker enter a heap, and what does that make the total time?

## Traps

- **Groups that never refill.** Ask: "Who should take the empty place after a hire?" Let them run `fixed-window-trap`.
- **One worker in both groups.** Ask: "Four workers and three candidates at each end. Who is in which group?" Let them run `overlap-trap`.
- **Hiring from the right on a tie.** Ask whether the choice can change a later session. Let them run `tie-goes-left`.
- **A total that is too small.** Ask how large the total can get. Let them run `max-cost-all`.

## Prerequisites

- Heaps for repeatedly taking the smallest value.
- Two positions that move toward each other.
