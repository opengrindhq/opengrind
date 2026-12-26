## Pattern

One jump for each position: a value in the array says which position to read next.

## Key insight

Each value is also a position. So each answer is two reads of the given array, with nothing to search for. The reads are safe only while the given values are still there.

## Questions that lead there

1. Show `question`. Position 0 holds 3. Which position does that name, and what is stored there?
2. How could you get to position 3 with only a walk from the front? Show `scan`, then step through it.
3. Which looks in the grid were wasted? What did you already know before each walk began?
4. How many looks does each position need if you jump? Show `jump`, then step through it.
5. What happens when a position names itself?
6. Suppose you write each answer into nums instead. Which later position still needs the 3 at position 0? Show `overwrite`, then step through it.
7. Every value is below n. If you add n to a slot, the box at one position, what is its remainder by n?
8. So how can one slot hold its old value and its answer? Show `both-in-one`, then step through it.
9. How do you get only the answers out at the end? Show `keep-answers`, then step through it.

## Traps

- **Writing answers into the input.** Ask: "What does position 0 hold by the time position 2 reads it?" Let them run `three-cycle-trap`.
- **Copying nums[i] itself.** Ask: "Is that the answer, or the position of the answer?" Let them run `single-cycle-six`.
- **Forgetting the remainder when each slot holds two numbers.** Ask: "Has the slot you are reading already changed?" Let them run `three-cycle-trap`.

## Prerequisites

- Reading an array by position, counting from zero.
- The remainder and the whole-number part of a division, for the version with no second array.
