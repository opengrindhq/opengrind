## Pattern

Sort the indices, not the values, so each result can be written back to where its item came from.

## Key insight

An athlete's place is one more than the number of higher scores. With the scores in order, highest first, that number is how many come before it.

## Questions that lead there

1. Show `question`. Who gets gold here, and how did you find them?
2. Who gets silver, and what did you have to look at again?
3. What would it cost to do that for every place? Show `rounds`, then step through it.
4. Look down one column of that picture. How often was the lowest score looked at?
5. Pick any athlete. What do you need to count to know their place?
6. How could the scores be arranged so that you never have to count? Show `in-order` at its start.
7. The answer follows the input order. What must travel with each score when you move it?
8. Step through `in-order`. At each step, count the blue scores and say the place before you read it.
9. Which places get a medal name, and what do the others get?

## Traps

- **Numbering places from 0.** Ask: "Three athletes scored higher than this one. What is their place?" Let them run `fourth-place-label`.
- **Writing labels in sorted order.** Ask: "Whose label is entry 0 of the answer?" Let them run `three-typical`.
- **Handing out three medals every time.** Ask what happens when only two athletes took part. Let them run `two-athletes`.

## Prerequisites

- Sorting with a comparison or key of your own.
- Reading and writing an array by index.
- Turning a number into text.
