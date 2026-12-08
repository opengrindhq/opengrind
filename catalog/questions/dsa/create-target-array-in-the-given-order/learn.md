## Pattern

Follow the operations in the stated order, on a list that changes as you go.

## Key insight

Each placement can push later values one step to the right. So the result depends on the order: a later pair can land in front of, or between, values placed earlier. Doing the placements exactly in the given order is the whole job, and with at most 100 values the shifting costs nothing.

## Questions that lead there

1. After the first pair, what is in the target? After the second?
2. When a value lands at a position already in use, what happens to the value that was there?
3. Does the order the pairs are read in change the answer? Why?
4. Which operation in your language does the placing and the shifting for you?

## Traps

- **Overwriting the slot instead of inserting.** Ask what happens to the value already at that position. Let them run `overwrite-trap`.
- **Reading the pairs from the back.** Ask whether the last pair should land first. Let them run `reverse-front`.

## Prerequisites

- Lists and their indices.
- Inserting an item at a given position in a list.
