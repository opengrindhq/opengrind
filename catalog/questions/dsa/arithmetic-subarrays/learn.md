## Pattern

Sort first, then compare neighbours. It fits when the order of the values is free and the rule is about the gaps between them.

## Key insight

A progression only climbs, only falls or stays level. So the one order worth checking is smallest to largest, and there every gap must equal the first.

## Questions that lead there

1. Show `question`. Take the first query's values, 3, 1 and 2. Can you rearrange them so that every gap is the same?
2. Show `order-given`, then step through it. Why is its first answer wrong, when each gap it measured was right?
3. Trying every order would be safe. How many orders do ten values have?
4. In a progression the same gap repeats. If that gap is above 0, what does the list do from start to end? What if it is below 0?
5. So how many orders of the values are worth checking?
6. Show `gaps-in-order`, then step through it. What does the first gap decide for all the others?
7. In the second query, one gap differs. Why does that rule out every other order too?
8. Could you do it without sorting? The smallest value, the largest and the count fix where the values must stand. Show `spots-hit`, then step through it. What did that version forget to ask?
9. What does one query cost, and what do 500 of them cost?

## Traps

- **Checking the order given.** Ask: "Does the answer change if I shuffle the values?" Let them run `order-trap`.
- **Checking only that values land on spots.** Ask: "Can two values land on the same spot? What does that leave empty?" Let them run `grid-repeat-trap`.
- **Sorting the array itself.** Ask: "What does the next query read after this one has sorted?" Let them run `overlap-after-sort`.
- **Turning away two values.** Ask: "How many gaps do two values have, and what could disagree with it?" Let them run `two-values`.

## Prerequisites

- Sorting a list, and what a sort costs.
- Copying part of an array, with both ends included.
