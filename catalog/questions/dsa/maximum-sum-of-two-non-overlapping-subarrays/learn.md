## Pattern

Two runs of fixed lengths that must not overlap. Fix the later run, and keep the best earlier run while sweeping right. Prefix sums give each run's total in one subtraction.

## Key insight

The later run adds the same amount whichever earlier run goes with it. So only the largest run that ends before it matters, and one number remembers that.

## Questions that lead there

1. Show `question`. Which positions may the two runs take, and which may they not?
2. How would you find the best pair with no cleverness? Show `every-pair`, then step through it.
3. For a thousand numbers, about how many pairs is that, and how much adding does each one cost?
4. Suppose I tell you which run comes later. Show `fixed-later` up to the later run. Which earlier run would you pick, and why? Then show the last stage.
5. The later run moves one place right. Which earlier runs are allowed now that weren't before? Do any stop being allowed?
6. So what is the least you have to remember from the past?
7. How can you get a run's sum without adding it up again? Show `running-totals`, then step through it.
8. Put it together: show `sweep` and step through the first three steps. Which cells of the grid are still blank, and what do they have in common?
9. What does the second sweep do? Step through the rest.
10. What would you miss with only one sweep? Show `one-order`, then step through it.

## Traps

- **Only one order.** Ask which length may come first. Let them run `later-first-window`.
- **Leaving a gap.** Ask what happens when one run ends right where the next begins. Let them run `touching-windows`.
- **Taking the best run of each length on its own.** Ask what happens when both want the same numbers. Let them run `shared-position`.
- **Adding up every pair.** Ask how much work `random-long` takes, with a thousand numbers and runs of 300 and 400.

## Prerequisites

- Prefix sums, or adding up a run of a list.
- One pass that keeps the best value so far.
- Careful positions at the two ends of a list.
