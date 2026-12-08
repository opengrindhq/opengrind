## Pattern

Matching by a lookup key, then one forced walk. Index the pieces by the number that must come first in each, then follow the chain from the start of the array.

## Key insight

Every number is distinct, so each piece is identified by its first number, and at most one piece can start at any position of the array. The walk is forced: look up the piece for the current number, check that it matches the array at that spot, and jump past it. There are no choices to make and nothing to undo.

## Questions that lead there

1. If there are 100 pieces, how many orders are there to try? Could you try them all?
2. Which piece could go first? What must the array start with?
3. Once a piece is placed, where does the next piece have to begin?
4. If two pieces could start with the same number, what would go wrong? Can that happen here?
5. How do you find the piece that starts with a given number without searching every piece?

## Traps

- **Same numbers, wrong order.** Ask: "Does the order of the numbers in the array matter, or only which numbers appear?" Let them run `same-numbers-wrong-order`.
- **Jumping without checking.** Ask: "Must the piece's numbers match the array, or is its length enough?" Let them run `piece-length-jump`.

## Prerequisites

- Dictionaries or maps from a key to a value.
- Comparing a slice of an array with a list.
- Why a forced walk needs no backtracking.
