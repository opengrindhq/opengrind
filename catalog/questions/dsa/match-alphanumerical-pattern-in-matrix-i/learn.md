## Pattern

Try every position of a small block in a grid, and check each block with a lookup table in each direction.

## Key insight

A letter cell can break the rules in two ways: its letter already has another digit, or its digit already belongs to another letter. One table answers each question, so every cell is read only once per block.

## Questions that lead there

1. Show `question`. What decides where a block sits, and which corners are possible here?
2. In what order must you try them, and when can you stop?
3. Take one block. What must hold for a fixed digit? For two cells with the same letter? For two cells with different letters?
4. Show `cell-pairs`, then step through it. Which cells break a rule at each corner?
5. How many pairs of cells does a pattern of 25 by 25 letters have?
6. When you reach a letter cell, what do you need to know about the earlier cells?
7. Say you write down the digit of each letter. Two cells hold 4, under a and b. Does that record object?
8. What would you write down to catch it?
9. Show `two-tables`, then step through it. At each red cell, which table objects, or is it neither?
10. Why are the tables empty again at each new corner?

## Traps

- **One table only.** Ask: "Can two letters stand for the same digit?" Let them run `same-digit-trap`.
- **Only the table from digits to letters.** A letter can then take a second digit unnoticed. Let them run `no-answer-row`.
- **Keeping the tables from one corner to the next.** Ask what a letter's digit in one block says about another block. Let them run `middle-match`.
- **Treating a fixed digit as taken.** Ask whether a letter may stand for a digit that is written in the pattern. Let them run `example-3`.
- **Stopping one corner early.** The last row and column a block can start in must be tried too. Let them run `example-4`.

## Prerequisites

- Reading a two-dimensional array by row and column.
- Hash maps, or small arrays used as lookup tables.
