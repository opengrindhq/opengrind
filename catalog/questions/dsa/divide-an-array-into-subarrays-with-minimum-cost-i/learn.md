## Pattern

Greedy choice: pay for what is forced, then take the two lowest of what is free to choose.

## Key insight

The first piece always starts at the first number. The other two can start at any two later positions, so the best starts are the two lowest later numbers.

## Questions that lead there

1. Show `question`. What does a piece cost, and does its length matter?
2. Where can the first piece start? So what do we always pay?
3. If I tell you where the second and third pieces start, what is left to decide?
4. How would you find the best pair of starts with no cleverness at all? Show `every-cut`, then step through it.
5. Is any pair of later positions not allowed?
6. So which two numbers would you start at? Show `cheapest-starts`, then step through it.
7. Swap one of those two for another later number. What can happen to the total?
8. Sorting orders every number, but how many do we use? What would you remember if you read the list once?
9. A new number is lower than the lowest one you hold. What happens to the old lowest? Show `keep-two`, then step through it.

## Traps

- **Taking the three lowest numbers anywhere.** Ask: "Which piece does the first number belong to?" Let them run `cheap-value-at-front`.
- **Losing the old lowest.** They write the new lowest over it and leave the second slot as it was. Let them run `example-4`, then ask what the second slot should hold after the 2 is read.
- **Skipping a number equal to the lowest.** Ask whether two pieces may cost the same. Let them run `min-size-equal`.

## Prerequisites

- Arrays and a single pass over them.
- Finding the smallest number in a list.
