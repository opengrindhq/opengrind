## Pattern

A window of fixed length slides along the string, and each window is one candidate code to record.

## Key insight

There are 2 to the power k codes, and a string of length n has at most n minus k plus 1 windows. Every code must show up as some window, so the answer is true exactly when the windows cover all 2 to the power k codes. Once a window is a number, moving it one step costs a fixed amount of work.

## Questions that lead there

1. How many codes of length k exist? How many windows does the string have? What does it mean if there are fewer windows than codes?
2. Which code does each window spell? Do two windows ever need to be compared letter by letter?
3. When the window slides one step, how much of the old window is still there?
4. Can you keep the window as a number and update it with a shift and a mask?
5. What do you need to remember about the codes you have already seen?

## Traps

- **Counting windows instead of codes.** Ask: "If the string is long enough, does every code have to appear?" Let them run `pigeonhole-trap`.
- **Dropping the last window.** Ask: "Which window does your loop reach last?" Let them run `last-window-needed`.

## Prerequisites

- Sliding a fixed-size window along an array or string.
- Bits and masks: shifting, OR, and AND with a mask.
