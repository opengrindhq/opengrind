## Pattern

Interval DP: solve every stretch of the expression from its shorter stretches, and keep all the values each one can make.

## Key insight

In any grouping, one operator runs last. By then each side is a single number. So the values of a stretch are the values of its left side joined with the values of its right side, for every operator that could be last.

## Questions that lead there

1. Show `question`. What is the correct value? Can you find another value by adding brackets?
2. An answer earns 2 points if some brackets give it. With 15 operators, could you try every way?
3. In any one way, which operator ran last? Show `last-one`, then step through it.
4. Once you choose the last operator, what do you need to know about each side?
5. If the left side can make two values and the right side one, how many pairs must you join?
6. Two groupings give the same value. Do you need to keep it twice?
7. In which order would you solve the stretches, so that both sides are always ready?
8. Show `stretches`, then step through it. Before the last step, ask which cells will be read.
9. The table holds four values. Which is the correct one, and how do you find it? Show `correct-value`.
10. Show `scoring`, then step through it. Why must the correct value be checked first?

## Traps

- **Only going from left to right.** That is one grouping out of many. Ask how 70 can come from this expression. Let them run `left-right-trap`.
- **Checking the set first.** The correct value is in the set too, so it would earn 2 instead of 5. Let them run `example-1`.
- **Taking the left-to-right value as the correct one.** Multiplication runs before addition, wherever it stands. Let them run `mixed-sums`.
- **Scoring each different answer once.** Two students with the same answer both earn points. Let them run `min-size-sum`.
- **Joining with the wrong operator.** The split after a number uses the operator right after that number. Let them run `left-right-trap`.

## Prerequisites

- Sets, and joining every item of one with every item of another.
- Filling a table in an order where each cell needs only finished cells.
