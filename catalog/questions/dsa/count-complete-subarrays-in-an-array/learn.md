## Pattern

Count the complete stretches by where they start. A sliding window finds the first end that works for each start, and one sum counts the rest.

## Key insight

Once a stretch is complete, every longer one from the same start is complete too. And the first complete end never moves left when the start moves right. So one window, moving only forward, settles every start.

## Questions that lead there

1. Show `question`. How many different values does the whole list hold, and which stretches hold them all?
2. How would you count them with no cleverness at all? Show `every-stretch`, then step through it.
3. How many stretches is that for 1,000 numbers? For 100,000?
4. Look at one row. Once a cell is green, why does the row stay green?
5. So if the list has 7 numbers and a row turns green at end 3, how many stretches does that row add?
6. Now compare each row with the one above it. Can its first green cell be further left? Why not?
7. When the start moves on, one number leaves. When is the window still complete, and when must it grow?
8. What do you need to remember about the window to tell those two apart? Would a plain set do?
9. Show `slide-window`, then step through it. At each step, ask whether the next window will have to grow.
10. At start 4 the window runs out of list. Why can we stop there?

## Traps

- **Counting one stretch for each start.** Ask what happens to a complete stretch when it grows by one. Let them run `trap-minimal-window`.
- **Leaving a value in the counts at zero.** Then the window looks complete after the value has gone. Ask what the count holds once the 1 leaves. Let them run `pair-distinct`.
- **Adding the window's length.** The sum counts the ends still ahead, not the numbers inside. Ask how many stretches begin at the first 8. Let them run `example-3`.
- **Missing the first complete end itself.** In a list of 3 numbers, when only the last end works, that is one end, not none. Let them run `example-2`.

## Prerequisites

- A hash map that counts how often each value appears.
- A single pass with a running total.
- Counting the positions from `p` to the last one: in a list of `n` there are `n - p`.
