## Pattern

Selection sort: fill the slots from left to right, each with the smallest value left.

## Key insight

Once a slot holds the smallest value left, every value after it is at least as big. So that slot is finished, and the next pass only looks at what comes after it.

## Questions that lead there

1. Show `question`. Which value belongs in slot 0, and how did you find it?
2. How many values did you have to look at before you were sure?
3. Slot 0 already holds a value. Where can that value go so it isn't lost?
4. Show `scan-and-swap`, then step through its first pass. Why does nothing move while `j` is still walking?
5. After the first swap, does any later pass need to look at slot 0 again? Why not?
6. Step through the rest. Where does `j` start in each pass?
7. Why is there no pass for the last slot?
8. Show `front-grows`, then step through it. What happens in the pass where the smallest value left is already in its slot?
9. Must the scan look at the last slot? Show `stops-short`, then step through it.
10. How many comparisons do 100 values need? And how many if they are already in order?

## Traps

- **The scan stops one short.** The outer loop may skip the last slot, but the scan may not. Ask which positions the scan reads. Let them run `trap-last-smallest`.
- **Returning a new list.** Ask what the caller's array holds after the function returns. Let them run `descending-pair`.
- **Swapping with the wrong slot.** After the scan, j is at the last slot, not at the smallest value. Ask which position was remembered. Let them run `rotated`.
- **Copying instead of swapping.** Writing the smallest value into its slot destroys the value that was there. Ask where the old value is now. Let them run `reverse-five`.

## Prerequisites

- Arrays and positions.
- A loop inside a loop, with the inner one starting after the outer one's position.
- Swapping two values without losing one.
