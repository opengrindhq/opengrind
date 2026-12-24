## Pattern

Divide and conquer: choose the last step, solve the two sides on their own, then join every pair of their answers. Keep each piece's answers, because pieces come up again.

## Key insight

Every way of grouping has exactly one operator that runs last. It cuts the expression into two smaller ones that don't affect each other. So each value on the left joins with each value on the right.

## Questions that lead there

1. Show `question`. What values can this expression give, if you may put parentheses anywhere?
2. In each of those ways, which operator ran last? Show `last-one`, then step through it.
3. Once you choose the last operator, what is left to find on each side?
4. When does the cutting stop? What is the value of a piece that is one number?
5. Show `every-cut`, then step through it. What does the top box need before it can make a value?
6. If the left side has two values and the right side has three, how many values do they make together?
7. Can one way be made twice? Can two different ways give the same value?
8. In a longer expression, which pieces would you work out more than once? Does a piece's list ever change?
9. Show `pieces`, then step through it. At which steps is a whole piece read back?

## Traps

- **Going from left to right.** One pass gives one value, but this expression has five ways. Let them run `precedence-trap`.
- **Only cutting off the last number.** The right side can be longer than one number. Let them run `right-group-trap`.
- **Removing repeated values.** The answer has one entry for each way, not for each value. Let them run `triple-sum`.
- **Joining the sides in the wrong order.** Ask whether `a - b` and `b - a` are the same. Let them run `one-operator`.
- **No answer for a single number.** With no operator, the loop makes nothing, so every list above it is empty too. Let them run `number-only`.

## Prerequisites

- Recursion with a case that stops it.
- Two nested loops that join every item of one list with every item of another.
