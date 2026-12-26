## Pattern

Dynamic programming: count the good rows of every smaller set of balls, split by the type of the last ball, and build each count from smaller ones.

## Key insight

The next ball depends on two things only: how many of each type are used, and the type of the last ball. Rows that agree on both can share one count.

## Questions that lead there

1. Show `question`. What is wrong with the second row?
2. How would you count the good rows with no cleverness at all? Show `every-row`, then step through it.
3. After the first ball, why does each box have only one branch under it?
4. How long would that take for fifteen balls of each type?
5. Show `same-ending`. Which of A B and B A may follow each start? Ask before each stage.
6. So what must you know about a start to say how it can be finished?
7. Take a good row that ends in A, and take that A off. What can the row that is left end in?
8. So which two counts do you add to find the rows that end in A?
9. Show `table`, then step through it. Before each step, ask which two boxes a new box will add.
10. Why does a one-ball row need 1 added by hand?
11. Why do the three boxes on the last line add up to the answer?
12. Show `no-row`. Where do the zeros come from?
13. If they start with last set to A, show `blocked-start`. Which rows are lost?
14. If they build one row and stop, show `one-row`. What was dropped at each blue box?

## Traps

- **Starting as if an A came first.** Ask: "What is before the first ball?" Let them run `single-a`.
- **Stopping at one good row.** Ask: "If one row can be finished, how many can?" Let them run `mixed-small`.
- **Not checking the last ball.** Ask: "Is A A C counted?" Let them run `two-a-one-c`.
- **Counting the row with no balls as ending in every type.** Each one-ball row is then counted twice. Let them run `example-1`.
- **Listing every row.** Ask how many rows fifteen of each type make. Let them run `all-fifteen`.

## Prerequisites

- Recursion that tries each choice in turn.
- Filling a grid of values in a fixed order.
