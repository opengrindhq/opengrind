## Pattern

A sweep over the edges from left to right, with a max-heap of the buildings met so far. An ended building is removed only when it reaches the front.

## Key insight

The outline changes only at an edge, and its height there is that of the tallest building still standing. A max-heap keeps the tallest in front. Pop the front while it has ended, and then the front is the answer at that edge. What has ended behind it can wait, because only the front is read.

## Questions that lead there

1. Show `question` up to the outline. Follow the purple line from left to right. At which positions does its height change? Now show the key points.
2. Can the outline change halfway between two edges? Why not?
3. How would you find the height at one edge with no cleverness? Show `every-edge`, then step through it.
4. At x = 4 a building ends, but nothing is recorded. Why?
5. How many checks is that for 10,000 buildings?
6. From one edge to the next, how many buildings start or end? What could you keep, so you don't look at them all again?
7. Of the buildings you keep, which one do you need at each edge? What gives you the largest of a changing collection?
8. Show `sweep`, then step through it. At x = 4, the building of height 3 has ended. Why may it stay in the heap?
9. At x = 6 the front is popped. Can you trust the next one straight away?
10. What does the ground entry do for you at x = 8?

## Traps

- **Keeping ended buildings in front.** Ask what the height is once the first building has ended. Let them run `gap-between`, then `tall-ends-first`.
- **Popping only once.** Ask how many ended buildings can reach the front, one after another. Look at x = 6 in the picture again, or let them run `example-1`.
- **Recording at every edge.** Ask whether the outline moves where two buildings of the same height touch. Let them run `touching-equal`.
- **Ends before starts at one position.** Ask what the height is for a moment if the first building goes before the second one comes. Let them run `touching-equal`.
- **Several buildings with one left edge.** Ask which of them the outline follows, and which start to handle first. Let them run `same-left`.

## Prerequisites

- Sorting a list of events by more than one value.
- Heaps (priority queues): push, look at the front, and pop.
