## Pattern

Read the list as a set of pointers and follow them. Two walkers, one fast and one slow, find where the walk starts to repeat.

## Key insight

Every value points to a position, and there are only n + 1 positions with n values. Two positions point to the same place, so the walk from position 0 must enter a loop. The repeated value is where the loop starts.

## Questions that lead there

1. Write the brute force. How much extra memory does a set of seen values need?
2. Each value is also a valid position. If you go to position `nums[i]`, where do you land next?
3. Start at 0 and follow the jumps for a few steps. What do you notice after enough steps?
4. Why must two jumps land on the same spot?
5. If the walk loops, where is the first spot that two jumps reach?
6. How can two walkers find that spot without any memory?

## Traps

- **Summing the list.** Ask what the difference gives when a value appears three times. Let them run `triple-trap`.
- **Stopping at the first meeting.** Ask whether the meeting spot has to be where the loop begins. Let them run `meeting-trap`.
- **Looking only at neighbours.** Ask whether equal values have to sit next to each other. Let them run `repeat-first`.

## Prerequisites

- Arrays and index arithmetic.
- The pigeonhole principle: more items than slots means some slot holds two.
