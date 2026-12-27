## Pattern

Counting by line with hash maps: keep one count for each row, column, diagonal and anti-diagonal, and update it when a lamp goes out.

## Key insight

A query only asks whether some lamp stands on one of the four lines through its cell. So count the lamps on each line. A count above zero means lit, and one lamp going out takes one off four counts.

## Questions that lead there

1. Show `question`. Which cells does one lamp light? What does a query do after it is answered?
2. How would you answer one query with no cleverness? Show `each-lamp`, then step through it.
3. Which kind of query costs the most there, and how many tests is that with 20,000 lamps and 20,000 queries?
4. The query wants a yes or no. Does it matter which lamp lights the cell?
5. How many lines go through one cell? What would you like to know about each?
6. A row has a number. What number is the same for every cell on a diagonal? Show the first grid of `line-names`, ask about the other direction, then show the second.
7. Two lamps share a row and one goes out. What must you have remembered about that row?
8. Show `four-counts`, then step through it. Before each step, ask for the answer and for which counts will change.
9. The grid may have a billion rows. Where do the counts live?

## Traps

- **Remembering only that a line is lit.** One lamp goes out and the whole line is marked dark. Ask: "Who else is in that row?" Let them run `example-4`.
- **Counting a repeated position twice.** Show the picture of the repeated lamp and ask how many lamps are really on. Let them run `duplicate-lamp-trap`.
- **Switching off only the eight neighbours.** The query cell's own lamp goes out too. Let them run `one-lamp-repeat-queries`.
- **Switching off before answering.** The query is answered first, with every lamp still on. Let them run `lamp-next-to-edge`.
- **Keeping the whole grid in memory.** Ask how many cells a billion by a billion is. Let them run `far-apart-lamps`.

## Prerequisites

- Hash maps and sets, with lookups in constant time on average.
- Row and column positions in a grid.
