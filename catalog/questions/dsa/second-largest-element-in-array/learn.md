## Pattern

One pass over the list that keeps the largest value so far and the largest value below it.

## Key insight

Once two larger distinct values have been read, a value can never be the answer. So two slots are enough. When a new largest arrives, the old largest is the best value below it, so it moves down to second. A copy of the largest changes nothing.

## Questions that lead there

1. Show `question`. Which value is the largest? Which is the answer, and why isn't it the largest again?
2. If the list were sorted, where would you look? Show `each-once` up to the red place. What went wrong there?
3. What must happen before we read that place? Show the rest of `each-once`.
4. Sorting puts every value in order. How many of those values does the answer depend on?
5. You have read two larger distinct values. Can a smaller one still be the answer?
6. So what do you need to remember while you read the list once? Show `hold-two` at the start.
7. A new largest arrives. Where does the old largest go, and why is it the best choice? Step `hold-two` to the first 8.
8. A value is below the largest. When does it take the second slot? Step on to 7.
9. The next value equals the largest. What should change? Step `hold-two` to the end.
10. What if every value is the same? Show `stays-empty`, then step through it.

## Traps

- **Counting a copy of the largest as second.** Ask whether a copy of the largest is a different value. Let them run `repeated-top-trap`.
- **Starting the second slot at -1.** Ask what happens when every value in the list is below -1. Let them run `negative-pair`.
- **Losing the old largest.** Ask where the old largest goes when a bigger value replaces it. Let them run `rising`.

## Prerequisites

- A loop over a list, and comparing two values.
- Knowing what a distinct value is: each value counts once, however often it appears.
