## Pattern

A linear scan that remembers one thing about the past: the longest streak ending at the current value.

## Key insight

When a value keeps the step, the longest streak that ended one value ago grows by one. When the step changes, no streak can hold both steps, so only the last two values are left. That is a streak of length 2, not 1.

## Questions that lead there

1. Show `question`. What has to be equal for a part to count, and what is the shortest part that counts?
2. How would you find the longest one with no cleverness? Show `stretch`, then step through it.
3. Once a value breaks the step, why is there no point going further from that start?
4. Look at starts 2, 3 and 4 in the grid. Which work do they repeat?
5. Now read the grid by column: fix where a part ends. A new value keeps the step. What happens to the longest streak that ended one value ago?
6. Show `ending-here`, then step through it up to the 9. Next comes 8, and the step changes. Which starts can still work?
7. So how long is the streak that is left after the change? Step on and check.
8. The last value breaks the streak of 4. Where is the answer kept?
9. What must you remember from one value to the next, and what can you forget?

## Traps

- **Restarting at 1 after a change.** Ask which two values already share the new step. Let them run `reset-pair-trap`.
- **Comparing with the first step of the array.** Ask which step the current streak has. Let them run `two-equal-runs`.
- **Recording the best only when a streak breaks.** Ask what happens when nothing ever breaks it. Let them run `rising`.
- **Ignoring the sign of the step.** Ask whether up by 20,000 and down by 20,000 are the same step. Let them run `extreme-steps`.
- **Returning the last streak instead of the longest.** Ask which streak the array ends on. Let them run `inner-run`.

## Prerequisites

- Arrays, and subarrays as parts with nothing skipped.
- Keeping the largest value seen while moving along an array.
