## Pattern

Binary search, three times. First find the turning point, then search the ordered side before it, then the one after it.

## Key insight

Two values side by side show whether the mountain is still climbing or already falling. So each pair of reads halves the range that can hold the highest value. After that, each side is in order and can be halved too. The rising side has the smaller indices, so it goes first.

## Questions that lead there

1. Show `question`. Which indices hold the target here, and which one do we return?
2. Your code can only ask for one index at a time. How many calls does reading every index take, for 10,000 values and a limit of 100?
3. If the whole list only went up, how would you find the target with few calls? What breaks that here?
4. You read one index in the middle. Can you tell which side of the highest value you are on? What if you also read the index after it?
5. Show `find-peak`, then step through it. Before each step, ask whether it is a climb or a fall, and which cells that rules out.
6. After a fall, why does hi move onto mid and not past it?
7. Show `search-sides`. What can you say about the values on each side? Which side do we search first, and why?
8. Step through it. On the rising side, mid is above the target. Which half goes? Ask the same on the falling side.
9. How many calls do the three searches make for 10,000 values?

## Traps

- **Scanning from the left.** Ask how many calls that takes on a long list. Let them run `large-target-on-fall`.
- **Searching the falling side first.** Ask which index is smaller when a value is on both sides. Let them run `both-slopes-middle`, then show falling-first and step through it.
- **The same comparison on both sides.** Ask which way the values run after the peak. Let them run `far-slope`.
- **Searching only the rising side.** Ask where else the target could be. Let them run `only-on-falling-side`.
- **Stopping with one index unread.** The two side searches must still read when lo and hi are on the same index. Let them run `limit-low-on-fall`.

## Prerequisites

- Binary search on a sorted list, moving the two ends past the middle.
- Counting calls as a cost, not only how long the code runs.
