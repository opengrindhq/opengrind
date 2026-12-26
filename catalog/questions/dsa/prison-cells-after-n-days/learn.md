## Pattern

One fixed rule, applied again and again to a small state. The states must repeat, so a very long run can be cut short. This is cycle detection.

## Key insight

The row after a day depends only on the row before it. Once the end cells are empty, at most 64 rows can appear, so one must come back. From then on the days go round in a loop, and whole loops can be skipped.

## Questions that lead there

1. Show `question`. Which cells have matching neighbours? Why are the two ends empty?
2. How would you work out one day? Show `one-day`, then step through it. Why does the new day need a row of its own?
3. How long would a billion days take that way?
4. After day one, which cells can still be occupied? So how many different rows can there be?
5. If there are more days than rows, what must happen?
6. A row comes back. What do you know about the day after it, and the day after that?
7. How would you notice that a row came back? Show `remember`, then step through it. How long is the loop?
8. We are on day 8 and want day 25. How many of those days do you really have to work out? Show `skip`, then step through it.
9. Why count the days left from day 8, and not from day 0?

## Traps

- **Changing the row in place.** Ask: "Does this cell read yesterday's neighbour or today's?" Let them run `example-1`.
- **Simulating every day.** Ask: "How long does one day take, and how many days are there?" Let them run `billion-days`.
- **Walking n mod 14 days from the start.** Ask: "Does the row you started with ever come back?" Let them run `fourteen-days`.
- **Assuming a seven-day loop.** Ask: "Does every row come back after seven days?" Let them run `eight-days-edge`.
- **Measuring the loop, then counting from the starting row.** Ask which day the loop begins on. Let them run `twenty-eight-days`.

## Prerequisites

- Arrays, and reading the cells on either side of an index.
- Using a hash map to remember what has been seen.
- Remainders: what is left after taking out whole groups.
