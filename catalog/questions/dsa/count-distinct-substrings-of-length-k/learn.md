## Pattern

A window of fixed length that moves one letter at a time, with a hash set that keeps each piece once.

## Key insight

Every start position gives one piece of length k. A set ignores a piece it already has, so its size at the end is the number of different pieces.

## Questions that lead there

1. Show `question`. Which piece starts at position 1? Does it share letters with the first one?
2. What is the last position where a piece of length k can start?
3. How would you make sure a repeated piece counts once, using only the password itself? Show `compare`, then step through it.
4. Look at the grid. How does the work for one piece grow as we move right? What does that cost for 100,000 letters?
5. What single question does each row of the grid ask?
6. What could we keep, so that question takes one step? Show `collect`, then step through it.
7. When does the size of the set change, and when does it stay the same?
8. How many letters are read for one piece? So what is the total cost?
9. What happens when k is longer than the password?

## Traps

- **Counting every piece.** Ask what happens to the count when a piece comes back. Let them run `repeat-window-trap`.
- **Jumping k letters at a time.** Ask whether two pieces may share a letter. Let them run `increasing-letters`.
- **Starting too near the end.** Ask how many letters are left at the last position. Let them run `no-room`.
- **Stopping one start too early.** Ask which start gives the last piece. Let them run `whole-word`, where the only piece starts at position 0.

## Prerequisites

- Taking a slice of a string by its start and end.
- What a set does with a value it already holds.
