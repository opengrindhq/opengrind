## Pattern

Fixed-width chunking: step through a string one block at a time, and turn each block into a letter with a lookup table.

## Key insight

Every block is three characters wide, so each start is known before reading anything. Read in binary, a block is a number from 1 to 5, and that number can be its letter's position.

## Questions that lead there

1. Show `question`. Which characters give the kind, and where does the first base start?
2. Nothing marks where a base ends. How can you still tell the blocks apart?
3. What is the simplest way to always have the next block at hand? Show `cuts`, then step through it.
4. Look at the rows in `cuts`. What happens to the last block at every cut before its own?
5. Without cutting, at which position does the second base start? And the third?
6. Read `001`, `010` and `011` as binary numbers. What do you notice?
7. How could you lay out the letters so that a block's number finds its letter? Show `walk`, then step through it.
8. What sits in slot 0, and why does no base need it?
9. What should the answer be when the strand is only `000`?

## Traps

- **Stopping one block early.** Ask where the last block starts, and whether the loop reaches it. Let them run `dna-one-nucleotide`.
- **Starting at position 0.** The opening block is then read as a base. Let them run `example-1`.
- **Stepping by one.** The reads overlap and give extra letters. Let them run `example-2`.
- **Losing the space when there are no bases.** The answer still ends in a colon and a space. Let them run `empty-dna`.

## Prerequisites

- Taking a piece of a string by its positions.
- Reading a short binary number.
