## Pattern

A greedy choice from a pool of options that grows over time: keep the affordable options in a max-heap and take the best one each round.

## Key insight

Cash only grows, so a project that is affordable stays affordable. Each round, the most profitable affordable project is the right pick: it adds the most cash now, and more cash only opens up more options later. Sorting the projects by the cash they need lets you move each one into the pool exactly once.

## Questions that lead there

1. Which projects can you start with no cash at all?
2. Does finishing a project ever make another project unaffordable?
3. Among the affordable projects, why is the most profitable one the right next pick?
4. How would you keep track of the affordable projects as the cash grows?
5. What does it cost to rescan every project at each of up to 100,000 rounds?
6. What should happen once nothing is affordable?

## Traps

- **Taking projects in profit order.** Ask what happens when the most profitable project is out of reach at the start. Let them run `cheap-unlocks-rich`.
- **Freezing the affordable set.** Ask whether finishing a project can open new options. Let them run `stale-affordable`.
- **Starting with no affordable project.** Ask what the answer is when no project can start. Let them run `no-start`.

## Prerequisites

- Priority queues (heaps), and how to pop the largest value.
- Sorting pairs by one key.
