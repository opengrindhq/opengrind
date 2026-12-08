## Pattern

Collapsing a list of numbers into the blocks where they run on without a break.

## Key insight

Inside one block, each id is one more than the id before it. So the id minus its place in the list stays the same across the block. A missing id shifts that number, and the block breaks there.

## Questions that lead there

1. Look at the example table. Which ids sit next to each other with no gap between them?
2. Where does the first block end, and what is the next id in the table?
3. Take the ids 7, 8, 9 and 10. How far is each one from the id before it?
4. Take the ids 1, 2 and 3, and give each one its place in the list. What is the id minus its place for each?
5. Now do the same for 7 to 10. Is the difference the same for all four ids, and how does it compare with the first block?
6. Once every id has a difference, what would you group by to get one row per block?
7. What does your query return when one id is alone, such as 5 with 4 and 6 missing?

## Traps

- **Dropping the lone ids.** They keep only blocks with two or more ids. Ask: "What does the block containing 5 look like when 4 and 6 are missing?" Run `lone-ids`.
- **Joining across one missing id.** They treat a gap of one as no gap. Ask: "Is 4 in the table, and what does that mean for the block 1, 2, 3 and the block 5, 6?" Run `adjacent-one-gap`.
- **Stopping the block too soon.** They cap how far a block can reach. Ask: "What is the end of the block that starts at 100, and how many ids did your query count?" Run `one-long-run`.

## Prerequisites

- Selecting rows with WHERE and a comparison.
- Grouping rows and taking MIN and MAX of a group.
- The idea that a window function numbers rows in order.
- Reading a list of ids and spotting where it breaks.
