## Pattern

Work out what one target costs, then use counts to find the cheapest target in one pass.

## Key insight

Every element is either kept or changed, and a change is always one operation. So the target with the most copies leaves the fewest elements to change. The answer is the length of the array minus the highest count.

## Questions that lead there

1. Show `question`. Suppose every element must become 4. How many operations does that take?
2. Can one operation turn 9 into 4? Can it turn any value into any other?
3. Could a target cost less than one operation for each element that differs from it?
4. How would you find the best target with no cleverness at all? Show `every-target`, then step through it.
5. Each row of the grid has the same number of cells. What happens to the orange part when the green part grows?
6. Could a value that isn't in the array be a better target?
7. So what is the one thing you need to know about each value? How could you get it for all of them in one pass? Show `one-pass`, then step through it.
8. Two values share the highest count. Does it matter which one is the target?
9. Is the first element always a good target? Show `first-as-target`, one row at a time.
10. If there are only two different values, is one operation always enough? Show `values-not-copies`, one row at a time.

## Traps

- **Using the first element as the target.** Ask: what if the first value has only one copy? Let them run `first-element-trap`, where that gives 4 and the answer is 2.
- **Counting different values instead of copies.** Ask whether one operation can change two elements. Let them run `distinct-trap`, where that gives 1 and the answer is 2.
- **Returning the highest count itself.** Ask what the answer should be when nothing needs changing. Let them run `all-equal`, where that gives 4 and the answer is 0.

## Prerequisites

- A loop over an array.
- A hash map from a value to its count.
