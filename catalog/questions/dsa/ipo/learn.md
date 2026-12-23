## Pattern

A greedy choice from a pool that only gains options: sort by what unlocks each option, and keep the unlocked ones in a max-heap.

## Key insight

Cash never goes down, so a project you can start now stays within reach. Each round, the one that pays the most is safe to take: it leaves the most cash, and more cash never closes an option. Sorting by the cash needed lets each project join the heap once.

## Questions that lead there

1. Show `question`. The studio holds 1. Which projects can it start?
2. Of those, which would you finish first, and what does that open up?
3. How would you pick each round with no cleverness at all? Show `rescan`, then step through it.
4. How many reads is that for 100,000 projects and 100,000 rounds?
5. Can finishing a project ever put another one out of reach? Show `reach`, and before each step ask where the blue area will end.
6. Suppose you take a smaller profit than the best one in blue. Could that ever reach further?
7. The cash has just grown. What order of the projects makes the newly covered ones easy to find?
8. What do you need from the covered projects each round? What kind of pile gives you that quickly?
9. Show `heap-walk`, then step through it. Before each step, ask which projects join and which profit comes out.
10. What should happen when the heap is empty and rounds are left?
11. Would one walk from the largest profit down do the same job? Show `skipped-for-good`, then step through it.

## Traps

- **One pass in profit order.** Ask: "You skipped this one. Does it ever get another chance?" Let them run `cheap-unlocks-rich`.
- **Filling the heap only once.** Ask what the cash is after the first project, and what it covers now. Let them run `stale-affordable`.
- **Popping an empty heap.** Ask what the answer is when no project can start. Let them run `no-start`.
- **Subtracting the capital.** The cash is only needed, not spent. Ask what the studio holds after one project. Let them run `single-pick`.

## Prerequisites

- Sorting pairs by one of their two values.
- What a heap does: it gives back its top item, and takes in a new one, in O(log n) time.
