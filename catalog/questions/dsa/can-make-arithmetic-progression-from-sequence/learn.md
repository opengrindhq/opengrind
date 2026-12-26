## Pattern

Sort the numbers, then check one rule on every pair of neighbours. Sorting helps when you may choose the order and only one order can work.

## Key insight

Equal gaps all have the same sign, so a working order never turns back. It climbs all the way or falls all the way, or stays level when every number is equal. The falling order is the climbing one read backwards. So the sorted order is the only one to check.

## Questions that lead there

1. Show `question`. What makes a list of numbers an arithmetic progression?
2. Work out the gaps in the order given. Show `as-given`, then step through it. Is false the right answer?
3. How many orders would you have to try if you tried them all? What about 1000 numbers?
4. Show `one-order` up to the row that turns back. Can the two red gaps ever be equal?
5. Now show the climbing row. How many orders climb all the way?
6. Show the falling row. Does it need a check of its own?
7. How do you get the climbing order in code, and which gap do you compare the others with?
8. Show `every-gap`, then step through it. What must hold before you can return true?
9. The two ends are the right distance apart. Is that enough? Show `one-gap-off`, then step through it.
10. What does the check return for two numbers, and for numbers that are all equal?

## Traps

- **Checking the order given.** Ask whether the question lets you rearrange. Let them run `given-order-trap`.
- **Checking only the ends.** Ask what the numbers between the ends must do. Let them run `span-trap`.
- **Sorting numbers as text.** In JavaScript, a sort with no comparator puts 10 before 4. Let them run `shuffled-yes`.
- **Dropping repeated numbers.** Every number must be used, so a repeat can't be thrown away. Let them run `twins-pair`.

## Prerequisites

- Sorting a list of numbers.
- Walking a list and comparing each number with the next.
