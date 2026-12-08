## Pattern

Sorting with an operation that reverses the top part of a list. Build the sorted part from the largest value down, and leave the placed values alone.

## Key insight

A flip of length `k` only touches the top `k` plates. Once the largest unplaced plate is in its slot, every later flip can stay above it. Each value can reach the top with one flip and drop into its slot with another, so each value costs at most two flips.

## Questions that lead there

1. Which flip could move the plate at the bottom of the stack?
2. If a plate sits at index `i`, which flip lifts it to the top?
3. After the largest plate is in its slot, can a flip of the top `k` plates ever reach it?
4. If the largest plate is already on top, what single flip puts it in its slot?
5. Once the largest is placed, what is the next problem, and how is it the same as this one?
6. How many flips does each value need at most? Does that fit inside the limit?

## Traps

- **Using the index as the flip length.** Ask: "Where is the largest plate after this flip?" Let them run `trap-short-flip`.
- **Treating a plate on top as already placed.** Ask whether the top and the bottom are the same place. Let them run `trap-front-top`.

## Prerequisites

- Reversing part of an array in place.
- Finding a value's position in a list.
- Thinking about what an operation leaves unchanged.
