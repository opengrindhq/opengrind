## Pattern

Find, for each bar, how far its height can stretch left and right before a shorter bar stops it, and measure the rectangle that results.

## Key insight

Keep a stack of bars with rising heights. A bar is finished when a shorter bar arrives: its rectangle runs from the bar below it on the stack to just before the arrival. Each bar is pushed and popped once, so the whole row takes linear time.

## Questions that lead there

1. For one bar, what decides how far its rectangle can reach to the left?
2. And to the right?
3. If you walk left to right, which bars are still waiting for a shorter bar to stop them?
4. When a shorter bar arrives, which waiting bars can be closed, and what is their width?
5. What happens to the bars left waiting at the end of the row?
6. How could a bar of height zero help with that?

## Traps

- **Looking only one way.** Ask: "Can the rectangle reach left from the shortest bar?" Let them run `min-on-tail`.
- **Forgetting the last bars.** Ask: "What closes a rising run at the very end?" Let them run `rising-run`.
- **Zero-height bars.** Ask: "What is the widest rectangle when a zero bar splits the row?" Let them run `zeros-separated`.

## Prerequisites

- Stacks, with push and pop.
- Widths measured from indices.
- Reading a single loop that does more work only when things are popped.
