## Pattern

Questions about paths in a tree whose values change. Cut the tree into chains laid on one line (heavy-light decomposition), and keep a small summary of each stretch of the line in a segment tree.

## Key insight

Two stretches that alternate can only go wrong at the one step between them. So a stretch needs its two end heights and the directions of its first and last steps, and two stretches join in constant time.

## Questions that lead there

1. Show `question`. Does the path from city 3 to city 1 go up and down in turn?
2. How would you list the cities on a path? Show `walk`, then step through it.
3. What does the second question use again from the first? How long can one path be?
4. Show `join` with only the two stretches. Both alternate. What could still go wrong?
5. What must each stretch tell us so we can check that? Show the four facts, then the join.
6. One height changes. Which stretch has to be worked out again? Show the rest of `join`.
7. A tree isn't a line. Which child should a chain go on to, so that a path meets few chains? Show `chains`, then step through it.
8. Climb out of a chain. How much larger is the part of the tree you are in now?
9. Which stretches of the line would you keep ready? Show `change`, then step through it.
10. Now put it together. Show `ask`, then step through it. Which stretches are read backwards, and what does that do to the directions?

## Traps

- **Checking each stretch alone.** Ask what happens on the step between two of them. Let them run `change-then-ask`.
- **Treating a flat step as up or down.** Ask which way the step goes between two equal heights. Let them run `flat-step-trap`.
- **Forgetting to read a climb backwards.** Ask which city of the chain the path meets first. Let them run `star`.
- **Turning the heights round but not the directions.** Ask what an up step becomes when you walk it the other way. Let them run `star`.
- **Comparing the depths of the two cities, not of their chains' starts.** Ask where each end lands after its next climb. Let them run `example-3`.
- **Only checking that neighbours differ.** Ask what a steady climb would give. Let them run `rising`.

## Prerequisites

- Walking a tree from a chosen top, keeping each node's parent, depth and the size of its part.
- A segment tree with a change at one position and a question about a range.
- Joining two summaries when their order matters.
