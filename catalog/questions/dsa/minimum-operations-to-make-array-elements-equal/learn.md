## Pattern

Count how often each value appears, then use the most common value as the target.

## Key insight

Any target costs one operation for each element that differs from it. The most common value has the fewest differing elements, so it is the best target. One operation can change an element into any value, so nothing else limits the choice.

## Questions that lead there

1. Suppose the target is fixed. How many elements need one operation?
2. Does the cost of one element depend on which value it becomes?
3. Which value leaves the fewest elements to change?
4. How would you find the value that appears most often in one pass?

## Traps

- **Using the first element as the target.** Ask: what if the first element appears only once? Let them run `first-element-trap`.
- **Counting distinct values.** Ask whether a value that appears five times costs the same as one that appears once. Let them run `distinct-trap`.
- **Off by one when everything matches.** Ask what the answer should be when nothing needs changing. Let them run `all-equal`.

## Prerequisites

- A hash map or dictionary used for counting.
- Reading an array in a single pass.
