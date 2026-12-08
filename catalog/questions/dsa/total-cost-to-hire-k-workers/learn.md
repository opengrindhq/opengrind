## Pattern

Two groups that hold the candidates at each end of a shrinking line, each kept in a structure that gives its cheapest member.

## Key insight

Only the workers at the two ends can be hired, so each end keeps its cheapest candidates in a heap. A hire from one end brings in only the next worker from that same end. Once the two groups meet, every remaining worker is already in one of them, so the overlap rule takes care of itself.

## Questions that lead there

1. In the first session, which workers can be hired?
2. Among the first few workers and the last few, how do you find the cheapest quickly?
3. After you hire someone from the left, what changes in the left group?
4. Can a worker belong to both groups? What should happen when they overlap?
5. How much work does one session cost, and how many sessions are there?

## Traps

- **Groups that never refill.** Ask: "A hired worker leaves a group. Does the group ever get a replacement?" Let them run `fixed-window-trap`.
- **Hiring the right end on a tie.** Ask: "The two ends ask the same amount. Who stands earlier in the line, and does the choice change later sessions?" Let them run `tie-goes-left`.
- **One worker in two groups.** Ask: "When the groups overlap, can a single worker be counted twice?" Let them run `overlap-trap`.

## Prerequisites

- Heaps for repeatedly taking the smallest value.
- Keeping two pointers that move toward each other.
