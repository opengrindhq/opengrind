## Pattern

A clock moves forward through events. At each step, pick the best item among the ones that are ready, using a structure that keeps the smallest item at hand.

## Key insight

Only the tasks that are ready can be picked, and when the processor frees up it needs the shortest of them. Sorting by release time tells you which tasks have joined the pool. A min-heap keyed by duration and then by number gives the next task in logarithmic time.

## Questions that lead there

1. What happens to the processor at the very start, before any task is ready?
2. When it finishes a task, which tasks could it choose from? How do you find the shortest one?
3. If you scanned every task at each step, how much work would that be for 100,000 tasks?
4. Could you walk the tasks once, in the order they are released, and add each one to a pool as its time comes?
5. What structure keeps the smallest item at the front while items come and go?
6. How does the clock move forward when no task is ready?

## Traps

- **Serving in arrival order.** Ask: "Should the processor run the task that waited longest, or the shortest one?" Let them run `queue-order-trap`.
- **Ignoring release times.** Ask: "Can the short task start before it is released?" Let them run `short-late-trap`.
- **Losing the tie-break.** Ask: "When two tasks are equally short, which one comes first?" Let them run `tie-index-trap`.

## Prerequisites

- Sorting items by a key.
- Heaps: adding items and taking the smallest one.
- Simulating a clock that jumps to the next event.
