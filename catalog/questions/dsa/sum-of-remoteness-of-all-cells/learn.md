## Pattern

Connected components on a grid: walk each group of joined cells once, and combine the groups with a total worked out beforehand.

## Key insight

Joined cells reach the same cells, so they all miss the same sum: the total of all open cells minus their own group's sum. One group adds its size times that number.

## Questions that lead there

1. Show `question`. Which cells can the 5 reach? What is its remoteness?
2. The 5 touches the 8 at a corner. Why doesn't that join them?
3. What would it cost to walk out from every open cell of a 200 by 200 grid?
4. Show `same-view` up to the first cell's view. What will the 3, just below, be unable to reach? Then step on.
5. How can you get the 7 without looking at any cell outside the group?
6. So which two numbers do you need from each group, and which one from the whole grid?
7. How do you make sure each group is counted only once? Show `scan`, then step through it. At each open cell, ask whether a new group starts there.
8. During a walk, how do you remember the cells still to count? Show `walk`, then step through it. Before each step, ask which cells will go on the stack.
9. The scan starts at the top left. Are down and right enough for the walk? Show `one-way`, then step through it.
10. How much work does each cell cause? How large can the answer get?

## Traps

- **Walking only down and right.** Ask: "From the 4, how do you get to the 3?" Let them run `left-turn-trap`.
- **Adding what is outside once for each group.** Every cell in the group has that remoteness, so it is multiplied by the group's size. Ask: "How many cells miss that sum?" Let them run `example-2`.
- **Joining cells that touch at a corner.** Ask: "Which of the four moves takes you from the 2 to the 3?" Let them run `two-apart`.
- **Adding the blocked cells into the total.** Each one takes 1 away. Ask: "What does your total come to?" Let them run `twin-fours`.
- **Marking a cell when it comes off the stack.** Ask: "Can two cells put the same neighbour on before it comes off?" Let them run `example-1`.
- **A 32-bit answer.** Ask: "What if 20,000 cells of value 10,000 all stand alone?" Let them run `checkerboard-max` in Java or C++.

## Prerequisites

- Walking a grid with two nested loops, and checking that a cell is inside it.
- Putting items on a stack and taking them off the top.
