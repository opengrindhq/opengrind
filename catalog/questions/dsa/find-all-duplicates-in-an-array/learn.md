## Pattern

A list of numbers that point back into the same list. Use the list itself as the record of what you have seen, so no extra collection is needed.

## Key insight

Each number from 1 to n names one spot in the list. The first time you reach a number, mark its spot. If the spot is already marked when you reach the number, it is a repeat. A mark that keeps the number's value readable lets you read the list again without losing anything.

## Questions that lead there

1. How would you check one number against the rest of the list? How many checks does that take for all of them?
2. If a number is between 1 and n, which spot in the list could it point to?
3. What could you change about a spot to mark it, and still read the number that was there?
4. What do you do with a number whose spot is already marked? What do you do with the rest of the list?
5. Does your answer need every repeat, or just one?

## Traps

- **Stopping at the first repeat.** Ask how many numbers the answer needs. Let them run `sorted-pairs`.
- **Off by one at the top.** A number equal to n points one past the end if you forget to subtract one. Let them run `trap-at-n`.
- **Marking with the wrong value.** Writing a mark that drops the stored number, or flipping the number just read instead of the spot it points to. Let them run `two-late`.

## Prerequisites

- Reading and writing list positions.
- Absolute value of a number.
- What a set is, and what it costs in space.
