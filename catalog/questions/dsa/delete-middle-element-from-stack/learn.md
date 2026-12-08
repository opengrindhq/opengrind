## Pattern

Find a position in a sequence by counting, then rebuild the sequence around it.

## Key insight

Counting from the bottom, the middle of n elements is at position `(n - 1) // 2`. That picks the first middle when n is even. Deleting it just joins the part before it to the part after it.

## Questions that lead there

1. If the stack has 5 elements, how many sit below the middle? How many sit above it?
2. Does the same count work for 4 elements? Which element is left over?
3. Is there one formula for the position that works for both?
4. Once you know the position, what do you keep from either side?
5. What happens to the stack when its only element is removed?

## Traps

- **Taking the second middle.** Ask which of the two middles comes first from the bottom. Let them run `even-middle-trap`.
- **Keeping the middle.** Slicing up to the position but not past it leaves the element in place. Let them run `one-element`.
- **Searching by value.** Removing the first copy of the middle value deletes the wrong copy when values repeat. Let them run `repeats-even`.

## Prerequisites

- Indexing a list from both ends.
- Slicing or copying a list without changing the original.
