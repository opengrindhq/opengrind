## Pattern

Greedy by size: when each step size fits exactly into the next one, use as many of the biggest as fit, then move down.

## Key insight

Five 1s make a 5, three 5s make a 15, and four 15s make a 60. A group of small steps always swaps for one bigger step, so a best plan never holds a full group.

## Questions that lead there

1. Show `question`. What do you need to know about the two times before you pick any steps?
2. How do you turn `HH:MM` into one number? What is the gap in the first example?
3. What could the very last operation have been? What was left to solve before it?
4. Show `smaller-gaps`, then step through it. Why does each arrow start at a box that is already final?
5. In that picture, why does box 5 drop to 1?
6. Cover 15 minutes with steps of 1. Which groups could you swap for something bigger? Show `swaps`, one bar at a time.
7. When no swap is left, how many 1s, 5s and 15s can there be at most? How many minutes is that?
8. So how many 60s must a best plan use? Show `cut-down`, then step through it.
9. In that picture, what happens when a size doesn't fit at all?
10. Would this still work with steps of 1, 20 and 50? Try a gap of 60.

## Traps

- **Leaving out the 15.** Ask: "Is there one step that covers 15 minutes?" Let them run `fifteen-gap`, which returns 3 and not 1.
- **Subtracting the times as plain numbers.** Ask how many minutes pass from 04:50 to 05:00. Let them run `ten-minutes`.
- **Taking the hours and the minutes apart.** Counting the hour difference, then the size of the minute difference, goes wrong when the minutes go down. Let them run `one-hour-gap`.

## Prerequisites

- Cutting a string into parts and turning them into integers.
- Division that rounds down, and the remainder.
