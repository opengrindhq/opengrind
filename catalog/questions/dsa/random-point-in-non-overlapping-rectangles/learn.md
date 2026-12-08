## Pattern

Random choice weighted by size. Each rectangle's weight is its number of covered points, and a picker has to draw in proportion to those weights, quickly, on every call.

## Key insight

Give each covered point its own number. Then the weights become one long run of numbers, a running total tells you where each rectangle's run starts, and a single random draw below the total picks one point.

## Questions that lead there

1. If you pick a rectangle first and then a point, how often does a tiny rectangle come up next to a huge one?
2. How many covered points does one rectangle hold? Count the edges as well.
3. If each covered point had a number, what range would a random draw need?
4. Which rectangle does a drawn number fall in? How could you tell from the sizes alone?
5. The running totals always go up. What does that let you do with them?
6. Once you know the rectangle, how do you turn the leftover number into a point?

## Traps

- **Picking a rectangle first.** Ask: "How often does a 2 by 2 block come up next to a 2001 by 2001 block?" Let them run `lopsided`.
- **Dropping the top and right edges.** Ask: "Is a point on the top edge covered?" Let them run `perimeter-trap`.

## Prerequisites

- Arrays and a single pass over them.
- Integer division and remainders to turn a number into a row and column.
- Binary search on a sorted list.
