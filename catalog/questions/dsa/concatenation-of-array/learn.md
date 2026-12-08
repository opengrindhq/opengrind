## Pattern

Read the input by position and write each value to the answer once per block.

## Key insight

The answer is the input followed by a second copy of it. Position `i` in the second block reads the same input position as position `i` in the first, so no value is skipped, merged or moved.

## Questions that lead there

1. How long is the answer compared with the input?
2. For one position `i`, what sits at `i` and at `i` plus `n` in the answer?
3. Does a value that appears twice in the input appear twice in the answer, or once?
4. Could you write the input out, then write it out again?
5. Which order should the second block follow? Check the examples.

## Traps

- **Reversing the second block.** Ask what order the example output shows for the second block. Let them run `reversed-copy-trap`.
- **Keeping only distinct values.** Ask how many times a repeated value appears in the answer. Let them run `dedupe-trap`.

## Prerequisites

- Lists and indexing by position.
- A single pass over a list.
