## Pattern

Count in how many groups each value appears, counting each group once.

## Key insight

The question is about lists, not copies. Once each list is reduced to its distinct values, a value's count is the number of lists it belongs to, and the answer is every value whose count reaches two.

## Questions that lead there

1. How many lists must hold a value before it counts?
2. If a value appears three times in the first list, how many lists does it appear in?
3. What is a quick way to see each list's values without repeats?
4. Once you have a count per value, what is left to do?
5. Could a value be in only one list and still reach two? Why not?

## Traps

- **Counting copies.** Ask whether two copies in one list make two lists. Let them run `repeated-in-one`.
- **Checking only two lists.** Ask what happens to a value that is in the first and third lists only. Let them run `first-and-third-only`.

## Prerequisites

- Sets and how membership works.
- Counting with a map from key to count.
