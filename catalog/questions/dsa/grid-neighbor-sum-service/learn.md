## Pattern

Do the work that depends only on fixed data once, in the constructor. Then each call is a lookup and a few steps around one cell.

## Key insight

The grid never changes, so a value's row and column never change. Record them all in one pass, and no call has to search.

## Questions that lead there

1. Show `question`. Which cells does `adjacent_sum` add, and which does `diagonal_sum` add?
2. A call gives you 8. What do you need to know before you can add anything?
3. How would you find it with no preparation? Show `search-again`, then step through the first call.
4. Before stepping into the second call, ask: what will it read, and what will it learn?
5. What could change a value's place between two calls?
6. So when is the best time to find the places, and what would you write down? Show `record`, then step through it.
7. With that ready, what does a call still have to do? Show `around`, then step through it.
8. At the bottom edge, how does the code know a place isn't there?
9. Is it enough to check that the row and column are less than `n`? Show `wrap`.

## Traps

- **Checking only the far edges.** An index of -1 wraps to the other side in Python. Let them run `corner-trap`: it returns 14, not 2.
- **Checking the row but not the column.** Ask which sides of the grid a corner step can cross. Let them run `bottom-right`.
- **Mixing up row and column.** Storing one order and reading the other still works for a value in the middle. Let them run `left-column`.
- **Adding the value itself.** A loop over the whole 3 by 3 block also visits its centre. Let them run `middle-of-grid`.

## Prerequisites

- Reading a cell of a grid by row and column.
- A class that keeps data between calls.
- Looking up an entry by its key.
