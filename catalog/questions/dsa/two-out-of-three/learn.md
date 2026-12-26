## Pattern

Votes in a hash map: each list adds one vote to every value it holds, and the values with enough votes are the answer.

## Key insight

The question counts lists, not copies. A set keeps each value of a list once, so a list gives a value at most one vote. A value's votes are then the number of different lists that hold it.

## Questions that lead there

1. Show `question`. Is 8 in the answer? Is 5? What did you look at to decide?
2. How would you find the answer with no cleverness, starting from the first value of `nums1`?
3. What does that cost when each list has 100 values? Which values does it read again and again?
4. Suppose you may read each list only once. What would you remember about each value?
5. `nums1` holds 8 twice. How many votes should `nums1` give to 8?
6. What could you do to a list so that its extra copies disappear?
7. Show `votes`, then step through it. Before `nums3` is read, ask which values can still reach two votes.
8. When every list is read, which entries do you keep? What about a value with three votes?
9. Can a value get two votes while only one list holds it? Why not?

## Traps

- **Letting every copy vote.** Show the picture named copies, then step through it. Ask: "How many lists hold 7?" Let them run `repeated-in-one`.
- **Stopping after two lists.** Show the picture named shortcut, then step through it. Ask: "How many pairs can you make from three lists?" Let them run `first-and-third-only`.
- **Keeping only the values with exactly two votes.** Ask: "How many votes does a value in all three lists get?" Let them run `example-3`.

## Prerequisites

- Lists, and a loop inside a loop.
- Sets, which keep each value once.
- A hash map from a value to a number.
