## Pattern

Keep one number per unit, its owner's id, with 0 for free. Every call is a single pass over that row, and `allocate` keeps a count of free units side by side.

## Key insight

A unit in use splits the row, so the count goes back to 0 there. The first unit where the count reaches the size is the end of the leftmost block. With 1,000 units and 1,000 calls, a pass per call is about a million steps, so nothing cleverer is needed.

## Questions that lead there

1. Show `question`. After the first two `allocate` calls, which units are in use, and by whom?
2. What is the least you must remember about each unit to answer both kinds of call?
3. Show `owners`, then step through it. When owner 7 is freed, how does the row know which units to clear?
4. On the last call three units are free. Why does it return -1?
5. You walk from the left, looking for a block. What one number do you carry from unit to unit?
6. What should happen to that number at a free unit? And at a unit in use?
7. Show `find-block`, then step through it. When the count reaches the size, you are at the block's last unit. How do you get its first one?
8. How do you know there was no block further left?
9. Show `clear-owner`, then step through it. Why does it keep going after it has cleared a unit?
10. What if we took any free units, as long as there were enough? Show `split-block`, and stop before the last step. What should the last call return?
11. How many steps is one call? How many for 1,000 calls on 1,000 units?

## Traps

- **Taking free units that are not side by side.** Ask: "Two units are free. Can they always be one block?" Let them run `scattered-free`.
- **Setting the count to 1 at a unit in use.** Ask: "Is this unit part of the block you are counting?" Let them run `example-2`: the second call returns 0 instead of 1, a unit that is already in use.
- **Starting the block one unit off.** Ask: "The count is 2 and you are at unit 1. Where did the block start?" Let them run `example-1`: the first call must return 0.
- **Stopping after the owner's first block.** Ask: "Could this owner have more units further on?" Let them run `example-3`, where the call that frees owner 7 must return 3.
- **Choosing the tightest gap.** Ask: "Which gap did the question ask for, the leftmost or the best fit?" Let them run `leftmost-not-tightest`.

## Prerequisites

- An array read from left to right, with a count that can be reset.
- A class that keeps its state between calls.
