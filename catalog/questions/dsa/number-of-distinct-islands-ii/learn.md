## Pattern

Flood fill each island once, then give its shape a name that stays the same when the island slides, turns or flips.

## Key insight

A shape can be drawn in only eight ways, and two islands of one shape make the same eight copies. Slide each copy so its smallest row and column are 0, and sort its cells to get its key. The smallest of the eight keys is the island's name. A set counts the different names.

## Questions that lead there

1. Show `question`. How many islands are there, and which of them match?
2. How would you collect each island's cells once? Show `collect`, then step through it. Why is a cell marked as seen when it goes on the stack?
3. Two islands match, but sit in different places. What can you do to both lists of cells so the place no longer matters?
4. A cell is at row `x`, column `y`. Where can it go after a flip? What does swapping `x` and `y` do?
5. In how many ways can one shape be drawn, if you count every turn and flip?
6. Two islands have the same shape. If you make all the copies of each, what is true about the two sets of copies?
7. Which one of those copies could stand for the shape, so that both islands pick the same one?
8. Show `eight` at its start. Which board will turn green for the first island? Step through it, and ask the same for the second.
9. Show `flips` and step through it. What would the count be if we stopped after the turns?
10. Could two different shapes ever get the same name?
11. Sorting puts a log factor in the time. Where does the rest of the time go?

## Traps

- **Turning without flipping.** Ask whether an L can become a J by turning alone. Let them run `mirror-pair`.
- **Comparing the cells as they stand.** Ask what a quarter turn does to a domino. Let them run `turned-pair`.
- **Forgetting to slide the copies.** Ask what differs between two flat dominoes in one row. Let them run `two-flat-dominoes`.
- **Not sorting the cells.** The walk may meet the same shape's cells in another order. Let them run `example-1`.
- **Not marking cells as seen during the walk.** Part of an island is then taken for a new one. Let them run `single-domino`.

If they ask why the smallest key: the largest would do as well. All that matters is that every island of one shape picks the same copy.

## Prerequisites

- Grid neighbours, bounds checks, and a stack or queue for a flood fill.
- Sets, and sorting pairs of numbers.
- What a quarter turn and a mirror image are.
