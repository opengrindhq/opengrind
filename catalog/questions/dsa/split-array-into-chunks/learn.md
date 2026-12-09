## Pattern

A single pass over an array in fixed-size jumps, cutting it into consecutive pieces.

## Key insight

Every chunk is fixed by where it starts: `0`, `size`, `2 * size` and so on, while the start is still inside the array. Each chunk ends at its start plus `size`, or at the array's end if that comes first. Only the last chunk can be cut short, and the loop stops on its own once the start passes the end, so there is never an empty chunk.

## Questions that lead there

1. Cut the first example by hand. Where does each chunk start?
2. What do those start positions have in common?
3. Where does a chunk end? When can that end fall past the array?
4. How many chunks do you get for 8 numbers in groups of 3? For 6 numbers in groups of 3?
5. If you loop over start positions instead of counting chunks, do you still need that count at all?
6. Does your way of taking the rest copy elements more than once? How many copies for size 1?

## Traps

- **Dropping the leftovers.** They count full chunks by dividing and rounding down, so a short last chunk never appears. Ask: "Where do the numbers after the last full chunk go?" Let them run `short-tail-trap`, then `size-above-length`.
- **An extra empty chunk.** They add one to the rounded-down count to catch the leftovers, which makes an empty chunk when the length divides evenly. Ask: "How many chunks when nothing is left over?" Let them run `exact-multiple-trap`.
- **A list holding one empty chunk for an empty array.** Ask what the loop should produce when there is nothing to cut. Let them run `empty`.
- **Copying the rest every time.** They keep the remainder as a fresh list after each cut, or pop from the front, so each step copies everything left. Ask how much work that is when size is one. Let them run `size-one-row`.

## Prerequisites

- Array indexing and half-open ranges (start included, end not).
- Slicing or copying a range of a list in your language.
- Counting how much copying a loop does.
