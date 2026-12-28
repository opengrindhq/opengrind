## Pattern

A sweep line over sorted edges: move from one edge to the next, and keep a running width.

## Key insight

Between two neighbouring edges the line cuts through the same total width. So the area below grows at a steady rate, and one division finds the exact height.

## Questions that lead there

1. Show `question`. If I give you a height, how would you work out the area below the line?
2. Can we test every height that way? What if the answer isn't a whole number?
3. Raise the line slowly from the ground. When does the area below grow fast, and when does it grow slowly?
4. At which heights can that speed change? Show `stretches`, up to the edges.
5. Now show one stretch. How much area does each unit up add there? Does the shared part count once or twice?
6. How does one square change the width, and at which two heights? Show `notes`, then step through it.
7. Show `climb`, then step through it. Before the last step, ask: 8 is below the line and we need 18. How much higher does the line go?
8. What happens in the gap between 2 and 3, where the line cuts nothing?
9. If exactly half is reached just before a gap, which height is the answer?

## Traps

- **Counting a square only when it is wholly below.** Ask how much of a cut square is under the line. Show the last picture, whole squares only, then let them run `single-square`: they get 7, and the answer is 5.
- **Counting shared area once.** Ask what the statement says about two squares that overlap. Let them run `overlapping-mix`.
- **Climbing on when exactly half is reached.** A test for "more than half" walks through the gap. Let them run `far-apart`: it returns 100, not 1.
- **Dividing by the wrong width.** Ask which stretch the line stops in, and what width it cuts there. Using the width of the next stretch fails on `example-2`.
- **Halving a range of heights too few times.** Halving the range of heights again and again also finds the line. But 30 halvings of a range of two billion leave a range almost 2 wide. Let them run `huge-square`.

## Prerequisites

- Sorting, and a map from a height to a number.
- The area of a rectangle, and dividing an area by a width to get a height.
