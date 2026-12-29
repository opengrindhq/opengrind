## Pattern

Search over sets, one point at a time, dropping a set as soon as it can't beat the best one found. This is backtracking with pruning.

## Key insight

A set's score is its smallest distance. Adding a point keeps the old distances and brings new ones, so the score can fall but never rise.

## Questions that lead there

1. Show `question`. You choose two of these points. What decides the score of a choice?
2. Suppose you go through the list and keep each point that is far enough from the ones kept. What could go wrong? Show `first-fit`, then step through it.
3. Which point spoiled that run, and could we have known when we kept it?
4. How would you find the best set with no cleverness at all? How many sets of three can you make from five points?
5. Show `one-short-distance`, the first square only. Which of the three distances is the score?
6. Now show the second square. A and C are 7 apart. What can a third point do to that 7?
7. We already have a set that scores 13. What does that say about every set with both A and C?
8. Say you add a point to a set whose score you know. Which new distances do you need, and how do you get the new score?
9. Show `cut-sets`, then step through it. At each step, ask whether the point stays before you show it.
10. At the end, C and D are 13 apart, and the best is 13. Why is that not worth trying?

## Traps

- **Keeping the first point that comes.** Ask whether that point has to be in the best set. Let them run `greedy-trap`: keeping the first point gives 15, and the answer is 20.
- **Starting from the two farthest points and adding the best next one each time.** Ask whether the best pair must be part of the best set of three. Let them run `mixed-edges`: this gives 49, and the answer is 66.
- **Checking a new point against the last one added only.** Ask which point in the set is nearest, and when it joined. Let them run `mixed-edges`: this gives 82.
- **Ending the loop one point too early.** The search may stop when too few points are left, but not when there are just enough. Let them run `example-3`, which would come out as 0.
- **Measuring the way round the edge of the square.** Distance is horizontal gap plus vertical gap, even straight across the middle. Let them run `inner-pair`: going round the edge gives 20, and the answer is 14.

## Prerequisites

- Recursion that undoes a choice before it tries the next one.
- Distance as horizontal gap plus vertical gap, also called Manhattan distance.
- Counting choices: five points make ten sets of three.
