## Pattern

Sort by a key that you compute from each value, with a second part to break ties.

## Key insight

A sort puts values in order by whatever it compares. The count of 1 bits sets the main order. When two values share a count, something else must decide, and here that is the value itself. Leaving the tie to the sort's stability gives the wrong answer.

## Questions that lead there

1. How many 1 bits does 6 have? Write its binary form to check.
2. Which of 6 and 5 should come first? What rule decides it?
3. If you sort on the count alone, what happens to values that tie?
4. What does the bit length of a number tell you? Does it match the count of 1 bits?
5. What would the key for each value need to contain?

## Traps

- **Forgetting the tie-break.** Ask: "When two counts are equal, what does the statement say about order?" Let them run `tie-order-trap`.
- **Using the bit length.** Ask: "Is the position of the top bit the same as the number of 1 bits?" Let them run `length-trap`.

## Prerequisites

- Sorting with a custom key.
- Binary numbers, and what a 1 bit is worth.
