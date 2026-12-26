## Pattern

Sort the points by day, then make one pass over the steps between them and count the bends.

## Key insight

The steps on one line are all equally steep, so a new step only has to match the one before it. To compare two steps exactly, repeat each until both cover the same days: multiply each rise by the other step's run. This is called cross-multiplying. The heights are integers, so nothing is rounded.

## Questions that lead there

1. Show `question`. Which points get joined, and what do you need to do first to know?
2. Show `by-day`, then step through it. Why does the second step need its own line?
3. A line already holds many steps. Which of them do you have to compare the next step with, and why is that enough?
4. What is the simplest way to compare how steep two steps are?
5. Show `decimals`, then step through it. Why do two different steps come out equal?
6. Two steps cover different numbers of days. What would make them easy to compare?
7. Show `same-days`, then step through it. How many times was each step repeated, and why that many?
8. Show `exact`, then step through it. By how much do the two heights differ?
9. What does your count start at, and when does it go up?
10. Show `scan`, then step through it. Why does the longer step stay on the first line?
11. Show `first-only`, then step through it. Which step should the last one be compared with?
12. What do you return for one point, and for two?

## Traps

- **Dividing to get decimals.** Ask: "Can two different steepnesses round to the same decimal?" Let them run `steepness-differs-slightly`.
- **Comparing every step with the first one.** Ask: "After a bend, which step is the line following?" Let them run `first-slope-repeats`.
- **Forgetting to sort.** Ask: "Which points does the drawing join?" Let them run `shuffled-bends`.
- **Counting a line for a single point.** Ask: "How many steps does one point make?" Let them run `example-2`.
- **Heights too big for the type.** Ask: "How large can a rise times a run get?" In JavaScript, plain numbers fail on `steepness-differs-slightly`. No test here catches 32-bit heights in C++ or Java, so ask them to work out the size.

## Prerequisites

- Sorting a list of pairs by the first value.
- Steepness as rise over run, also called slope.
- How large a number each integer type can hold.
