## Pattern

Greedy on sorted intervals. Sort by end, then give each interval only the numbers it lacks, as far right as they can go.

## Key insight

The interval that ends first needs two numbers inside it. Its last two are the best ones, because every other interval ends there or later. After that, only the two largest picks matter.

## Questions that lead there

1. Show `question`. Pick any number on the line. Which bars does it count for? How many numbers does each bar need?
2. Look at the interval that ends first. Two numbers must lie inside it. How far right can they be?
3. Show `slide` up to its first two numbers. Which other bars do they help?
4. Slide both numbers right to the interval's last two. Can they leave a bar they were in? Why not? Show the last stage.
5. Now take the interval that ends next. How many picks could it hold already? What do you do in each case?
6. If it holds just one, where should the second one go, and why there?
7. Many numbers are picked by now. Which of them do you have to compare with the next interval's start? Show `walk`, then step through it.
8. At the second step of `walk`, one stripe turns grey. Why can we forget it?
9. In `walk`, two bars end at the same place. Which one went first? What does the other one get from it?
10. What if the longer one went first? Show `tie`, then step through it and count the stripes. Then show `tie-right` and compare.
11. Look back at `walk`. Was a number ever added when no bar was short? What does that say about the total?

## Traps

- **Taking equal ends in the wrong order.** Ask which of two intervals with the same end has fewer numbers to choose from. Let them run `same-end-ties`.
- **Stopping at one pick.** Ask how many numbers an interval holds when only the larger pick lies inside it. Let them run `adjacent`.
- **Counting a pick on the start as outside.** Ask whether an interval that starts at 4 covers 4. Let them run `chain`.
- **Sorting by start.** Ask what a long interval that starts early leaves for a short one inside it. Let them run `example-4`.
- **Starting both picks at zero.** Ask what an interval that starts at 0 sees before anything is picked. Let them run `zero-start`.

## Prerequisites

- Sorting a list of pairs by one number, then by the other when they tie.
- Telling whether a number lies inside an interval whose ends count.
- Saying why a greedy step is safe, at least informally.
