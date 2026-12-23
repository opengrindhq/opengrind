## Pattern

Dynamic programming on a triangle, filled from the bottom row up. Each total is built from the two totals under it.

## Key insight

Every walk from a number goes through one of the two numbers it can step to. So its smallest total to the bottom is the number plus the smaller of those two totals. Starting at the bottom, both are always ready.

## Questions that lead there

1. Show `question`. From the tinted 9, which numbers can the next step reach?
2. What rule would you try first at each step? Show `cheaper-step`, then step through it. What did the rule fail to see?
3. If you knew the smallest total to the bottom from each of the two numbers under you, what would yours be?
4. Show `every-walk`, then step through it. Which place is worked out twice, and why?
5. How many walks does a triangle of 200 rows have? What would save the repeated work?
6. For which row do you know the totals with no work at all? Which row can you fill next?
7. Show `table`, then step through it. Why are the two totals under a number always filled already?
8. How would you read the walk itself off the finished table?
9. Once a row of totals is done, which rows do you still need? Show `one-row`, then step through it.
10. Why is it safe to write over `best[j]` going left to right? What would go wrong right to left?

## Traps

- **Taking the cheaper step.** Ask: "What can that small number force on the row after?" Let them run `greedy-trap`.
- **Taking the smallest total in the row below.** Ask which two places this number can step to. Let them run `adjacency-trap`.
- **Leaving out the number itself.** Ask what the total is when the triangle has one row. Let them run `single-negative`.

## Prerequisites

- Lists of lists, and reading a value by its row and position.
- A function that calls itself, and where it stops.
