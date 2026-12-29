## Pattern

Greedy on repeated places: cut the grid into tiles, count how often each place of the tile comes up, and fill the most repeated places first.

## Key insight

Every n by n block holds exactly one copy of each place of the tile. So choosing a place costs one from the limit, however many copies it has. The places with the most copies are the best value.

## Questions that lead there

1. Show `question`. How many ones can this grid hold, if each block may hold one?
2. What makes it hard to fill the grid one cell at a time?
3. Give the nine places of a 3 by 3 block the letters A to I and stamp them over the grid. Show `every-block`, then go through its stages. What does a block lose and gain when it moves one column?
4. So if you put a one on every copy of A, how many ones does that add to each block?
5. The limit is 4. How many letters may you choose?
6. Do all letters have the same number of copies? Show `count-copies`, then step through it.
7. Which letters should you choose first, and what if a group has more letters than you may still take? Show `spend-the-limit`, then step through it.
8. Could a filling that uses only some copies of a letter do better? Show `even-blocks`.
9. How many groups of letters are there when the grid is 1,000 by 1,000?

## Traps

- **Taking places in reading order.** The first places are not always the most repeated. Step through the reading order picture, then let them run `row-major-trap`.
- **Using one side twice.** Rows come from the height and columns from the width. Using the width for both goes wrong on `example-4`.
- **Rounding the copies down for every place.** The first rows and columns get one copy more when the grid doesn't divide evenly. Let them run `example-1`.
- **Not sorting the four groups.** The middle two can come in either order. On `example-4`, three rows by one column is fewer than two rows by two columns.

## Prerequisites

- Division with a remainder.
- Sorting pairs by their first number.
- Saying why a greedy choice is safe.
