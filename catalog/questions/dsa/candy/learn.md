## Pattern

Two passes in opposite directions, one for each neighbor, then the larger of the two answers.

## Key insight

The two rules travel in opposite directions, so take them one at a time. A pass from the left gives the fewest candies that suit every left neighbor, and a pass from the right does the same for every right neighbor. The larger of a child's two counts is the fewest that suits both.

## Questions that lead there

1. Show `question`. Which children must hold more than one candy, and which neighbor makes them?
2. How would you fix a row with no cleverness at all? Show `sweeps`, then step through it.
3. Why does each sweep settle only one more child? Which count did each child need, and was it final yet?
4. Forget the right neighbors for a moment. In which direction should you walk so that the left neighbor's count is always final? Show `left-pass`, then step through it.
5. At the end of that pass, which two children still break a rule?
6. What pass fixes those? Show `right-pass`, then step through it.
7. Each child now has two counts. What goes wrong if it gets fewer than the larger one? Show `keep-larger`, then step through it.
8. Say a child outrates the one on its left. What is that left child's count from the right pass? So can giving it the larger count cause a tie?
9. Could you use one array for both passes? Show `overwrite`, then step through it.

## Traps

- **Looking only left.** Ask: "Who makes the first child of a falling row hold more?" Let them run `strict-fall` on a plan with only the left pass.
- **Overwriting in the second pass.** Ask: "Can a count go down in the second pass?" Let them run `peak-then-drop`.
- **A rule for equal ratings.** Two neighbors with the same rating may hold different counts. Let them run `equal-pairs`.

## Prerequisites

- Arrays, and walking them from either end.
- Saying why a count is the smallest possible, at least informally.
