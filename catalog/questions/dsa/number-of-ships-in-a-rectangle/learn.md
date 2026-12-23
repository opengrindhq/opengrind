## Pattern

Divide and conquer: cut a rectangle into four parts that share no point, drop each part that says no, and cut the rest again.

## Key insight

A no rules out every point of a rectangle with one question. A yes is cut into four parts, and with at most 10 ships only 10 rectangles at any level can say yes. So the questions stay under 400.

## Questions that lead there

1. Show `question`. The code can't see the ships. What does one call tell you, and what does it leave out?
2. How would you count with no cleverness at all? How many questions is that for the largest rectangle?
3. A rectangle says no. How many of its points are settled?
4. A rectangle says yes. What could you ask next?
5. Show `four-parts`. If you add up the counts of the four parts, what must be true of the parts?
6. The middle column is 3. Which part does a ship in column 3 belong to? Now add the parts. If the learner leaves column 3 out of both sides, show `skipped-line`, then step through it.
7. When can you stop cutting and answer at once? There are two cases.
8. Show `walk`, then step through it. Before each step, ask what the answer rules out.
9. With 10 ships, how many rectangles at one level can say yes? How many levels are there? Show `most-questions`, then add its rows and the total.

## Traps

- **Leaving the middle line out.** Ask: "Which part holds a ship on the middle column?" Let them run `midline-ship`.
- **Asking about every point.** Ask how many points the whole plane has. Let them run `empty-plane`.
- **A rectangle one column wide.** Ask where its right half would start and end. Without a check, the call gets corners it doesn't accept. Let them run `one-column`.
- **Counting a yes as one ship.** A yes means one ship only when the rectangle is a single point. Let them run `inside-count`.

## Prerequisites

- Recursion that splits a range in halves.
- Counting the points of a range when both ends are included.
