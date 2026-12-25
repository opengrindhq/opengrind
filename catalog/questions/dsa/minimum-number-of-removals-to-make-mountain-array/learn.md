## Pattern

Dynamic programming on a list, run from both ends: save the longest climb ending at each value and the longest fall starting there, then join the two at every top. A binary search on the smallest tails makes each side faster.

## Key insight

Every mountain has one top. What is kept before it is a rising run that ends there, and what is kept after it is a falling run that starts there. The two sides don't affect each other, so each is worked out once and saved. A top needs both runs to be at least 2 long, and it is counted in both, so take one off.

## Questions that lead there

1. Show `question`. Which values would you keep, so they climb to one top and then fall? How many did you remove?
2. Removing the fewest is the same as keeping the most. What must be true of the values kept before the top, and of those kept after it? Does one side affect the other?
3. Can the first value be the top? Can the last?
4. How long can a climb be if it ends at a given value? Which values could come just before it?
5. Show `rebuilt`, then step through it. What does each new row share with the row above it? What could we save?
6. Show `climbs`, then step through it. Before each step, ask which values are green, and what the new up will be. Why does the second 4 get no help from the first?
7. Now the way down. Which end should you start from, so the values that come next are ready? Show `falls`, then step through it.
8. A value has an up and a down. Add them. What have you counted twice?
9. Show `tops`, then step through it. Before each step, ask how many values that top keeps. Why can't the 1 be a top?
10. Two climbs have the same length and end at 9 and at 4. Which one would you rather keep, and why?
11. So keep one smallest tail for each length. Show `smallest-tails`, then step through it. Before each step, ask which tail the value takes, and what length that gives it. Why does the second half read the list backwards?

## Traps

- **Keeping every smaller value on both sides.** Ask whether the left side still climbs if it dips. Show the picture dips and step through it. Let them run `keep-smaller-trap`.
- **Letting equal values follow each other.** Ask whether both 6s can stay in one mountain. Let them run `plateau-trap`.
- **Using the first value as the top.** Ask what comes before it on the way up. Let them run `top-at-the-start`.
- **Not turning the second list of lengths round.** Ask which value its first number belongs to. Let them run `example-1`.

## Prerequisites

- Arrays and nested loops.
- Binary search for the first item not smaller than a value, in a sorted list.
- The longest rising run that ends at each value, from Longest Increasing Subsequence. It helps, but the lesson builds it again.
