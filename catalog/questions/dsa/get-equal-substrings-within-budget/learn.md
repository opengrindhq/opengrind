## Pattern

A sliding window: a run of positions that grows on the right and shrinks on the left, with its total cost kept up to date.

## Key insight

No cost is negative. So once a substring is over the budget, a longer one from the same start is over it too, and that start is finished. Drop the left letter, take its cost out of the total, and keep everything else.

## Questions that lead there

1. Show `question`. What does it cost to change k into e? And e into y?
2. How would you find the longest one with no cleverness at all? Show `every-start`, then step through it.
3. Why can each walk stop the first time its total goes over the budget?
4. Look at two walks next to each other. Which costs does the second one add again?
5. You have the total of a substring. How do you get the total without its first letter?
6. A new letter takes the window over the budget. What can you say about its start? Show `window` and step to the letter that costs 3.
7. How many letters may have to leave before the window fits again? Step on to the end.
8. The window fits again. Could a later start with the same end do better?
9. There is a loop inside a loop. How many times can one letter come in, and how many times can it leave?

## Traps

- **Starting over.** Show the restart picture and ask what the red row would have given. Let them run `reset-trap`.
- **Checking one letter at a time.** Ask whether the budget is for each letter or for the whole substring. Let them run `each-cheap-sum-dear`.
- **Measuring too early.** Ask whether the window fits at the moment its length is taken. Let them run `all-equal-cost`.
- **Forgetting that a cost has no sign.** Ask what changing d into a costs. Let them run `falling-costs`.
- **Leaving no room for the exact budget.** Ask whether a total equal to the budget is allowed. Let them run `rising-costs`.
- **One letter dearer than the budget.** Show the too-dear picture and ask where the two ends are after that letter. Let them run `single-far`.

## Prerequisites

- Strings and positions counted from zero.
- Keeping a running total.
- Reading a letter's character code, and the absolute difference of two numbers.
