## Pattern

A sliding window over the robots, with a monotonic deque that keeps its largest charge ready.

## Key insight

Adding a robot never lowers a block's cost, so the left end only moves right. And once a bigger charge arrives, an earlier smaller one can never be the largest again, because its robot leaves first.

## Questions that lead there

1. Show `question`. What do robots 0 and 1 cost together, and which three numbers did you need?
2. How would you find the longest block with no cleverness? How many blocks is that for 50,000 robots?
3. A block is over budget. Could adding another robot ever bring its cost down? Why not?
4. So if a start is too expensive for one end, what do you know about every later end?
5. Which way can the left end move, then? Show `window`, then step through it.
6. In the grid, what do the crossed-out cells save us from doing?
7. The leftmost robot leaves. How do you update the running total? How do you update the largest charge?
8. A 9 arrives after a 5. Can that 5 ever be the largest again?
9. A 7 arrives after the 9. Why do we keep it?
10. What does that leave in line, and in what order? Show `waiting`, then step through it.
11. One robot can cause many removals. Why is the total still linear?

## Traps

- **A largest charge that never leaves.** Ask what the largest charge is once the robot with the 9 is gone. Let them run `stale-max-trap`: the answer is 3, and this mistake gives 1.
- **Forgetting to multiply by the number of robots.** Ask them to work out the cost of all four robots by hand. Let them run `example-1`: the answer is 3, and this mistake gives 4.
- **Ruling out equal charges.** Ask what happens when one of two equal charges leaves and only charges are stored. Trace charges 5, 5, 1 with running costs 1, 2, 2 and a budget of 10 by hand. The answer is 1, and this mistake gives 2.
- **32-bit numbers in Java or C++.** Ask how large the cost can get. The test `max-skewed` catches it: the cost wraps round to a small number, and blocks that are too expensive seem to fit.

## Prerequisites

- Arrays and positions.
- Keeping a sum up to date as items come and go.
- A deque: adding and removing at both ends.
