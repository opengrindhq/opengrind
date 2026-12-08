## Pattern

Filling gaps in a column by carrying the last known value forward, in a fixed order.

## Key insight

A missing value takes the last value that was there before it. A run of missing values all take the same value, so each run has to know where its own reading starts.

## Questions that lead there

1. In the example, what should check 2 show, and which earlier check gives you that value?
2. What about check 6? Is the check just before it missing, and what does that change?
3. In the several-nulls dataset, what should checks 3 to 5 show? How far back did you have to look for each one?
4. If you copy from the row directly above, what does check 3 show in that dataset, and why is that wrong?
5. In the falling-levels dataset, is the highest reading so far always the one to copy? Which reading should check 5 show?
6. How could you number the checks so that each reading starts a new group, and the missing checks after it share its number?
7. Before the first reading, what should the answer show, and why?

## Traps

- **Copying from the row above.** The copy comes from the check just before, which can be empty too. Ask: "What does check 3 copy when check 2 is also empty?" Let them run `several-nulls-in-a-row`.
- **Keeping the highest reading.** The query takes the highest reading so far. Ask: "Is the level higher or lower now than it was before?" Let them run `falling-levels`.
- **Filling the start with zero.** Early checks get 0. Ask: "Is there any reading to copy before the first check?" Let them run `leading-nulls`.
- **Assuming there is always a gap.** A log with no gaps should come back unchanged. Ask: "What should a log with no missing readings return?" Let them run `no-nulls`.

## Prerequisites

- Reading a column that can be NULL, and testing for it with IS NULL.
- Ordering rows by a number.
- Counting and taking a maximum over groups of rows.
- The difference between a row's own value and the value above it.
