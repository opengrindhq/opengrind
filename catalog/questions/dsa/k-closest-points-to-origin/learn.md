## Pattern

Top k with a heap: hold the best k seen so far, and let the worst of them leave when a better one arrives.

## Key insight

Once k points at least as near are held, a farther point can never be in the answer. So hold only k points in a max-heap, which always has the farthest one on top. That is the one to drop.

## Questions that lead there

1. Show `question`. Which points look nearest? How would you measure it?
2. Do you need the square root to say which of two points is nearer?
3. For one point, how could you tell it belongs in the answer? Show `count-nearer`, then step through it.
4. How many comparisons is that for 10,000 points?
5. Sorting is faster. Which part of the sorted order did nobody ask for?
6. Say you hold three points, you want three, and a fourth arrives. Which of the four can go, and why is that safe?
7. What do you need to find quickly, again and again? Which structure keeps it on top?
8. Show `farthest-leaves`, then step through it. Before each step, ask which point will leave.
9. What happens to a new point that is farther than everything held?

## Traps

- **Dropping the last point kept.** Ask: "Is the point you just kept always the farthest one?" Let them run `farthest-not-last`.
- **Adding |x| and |y|.** Ask: "Is (3, 0) really nearer than (2, 2)?" Let them run `manhattan-trap`.
- **Popping the nearest.** A min-heap has the nearest point on top, so popping it throws away the best one. Ask which end must leave.
- **Worrying about ties.** When points tie for the last place, any of them is accepted. Let them run `all-equal-distance`.

## Prerequisites

- Squared distance from the origin, and why it keeps the order.
- Heaps: push, pop, and reading the top.
