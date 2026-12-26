## Pattern

A drawing built one row at a time, where each row depends only on its position.

## Key insight

There are only two kinds of row. The top row and the bottom row are full rows of stars. Every middle row has a star at each end and `breadth - 2` spaces between. With a breadth of 1 the two ends are the same character, so every row is a full row.

## Questions that lead there

1. How many rows does the answer have, and how long is each string? Show `question`.
2. You could ask of every character whether it is on the outline. Which four questions would you ask?
3. Which of those questions have the same answer for a whole row?
4. So how many kinds of row are there? Show `row-by-row`, then step through it, asking for each row before it is built.
5. How many spaces does a middle row have when the breadth is 2 or more?
6. What does code give if it checks only for row 0? Let them say, then step through `bottom-row-hollow`.
7. What are the two ends of a row when the breadth is 1? Let them answer, then show `one-column`.
8. Does building whole rows write fewer characters than going one character at a time?

## Traps

- **Filling the inside.** Every row comes out full, so the middle row has no space. Let them run `three-by-three` and read its middle row.
- **Building the bottom row like a middle row.** The outline has a gap at the bottom. Let them run `three-by-three` and read its bottom row.
- **Writing two stars when the breadth is 1.** The middle-row rule writes a star for each end, but there is room for one. Let them run `example-3`.

## Prerequisites

- Loops over rows and columns.
- Building strings from characters.
