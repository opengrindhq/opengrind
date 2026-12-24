## Pattern

A single pass that carries one count: it grows on a rise, and goes back to one on a drop or a level step.

## Key insight

Whether a value joins the run depends only on the value just before it. So the run ending here is the run ending one position earlier, plus one, or just this value alone. No value needs a second look.

## Questions that lead there

1. Show `question`. Where does each run end, and why there?
2. How would you find the longest run with no cleverness at all? Show `every-start`, then step through it.
3. Look down the columns of that grid. Which values are read by more than one walk?
4. How many comparisons is that for 10,000 values that all rise?
5. Can a walk that starts in the middle of a run ever be the longest? Why not?
6. Say the run ending at the previous value has length 4. This value is greater. How long is the run ending here? What if it is not greater?
7. So what do you need to remember, and what can you forget? Show `one-pass`, then step through it.
8. When a run breaks, why does the count go back to one and not to zero?
9. What if we compared each value with the first value of the run? Show `wrong-compare`, then step through it.

## Traps

- **Comparing with the run's first value.** Ask: "Is each value bigger than the one right before it?" Let them run `compare-to-run-start`.
- **Letting equal values count.** Ask what the statement says about two equal values in a row. Let them run `flat-run`.
- **Going back to zero.** Ask: "Which run does the value that broke this one belong to?" Let them run `best-in-middle`.
- **Starting the best at zero.** Ask for the answer when the list has one value, so the loop never runs. Let them run `one-element`.
- **Measuring from every start.** Ask how much work a list that only rises takes that way. Let them run `max-rising`.

## Prerequisites

- Looping over a list with an index.
- Keeping the largest value seen so far.
