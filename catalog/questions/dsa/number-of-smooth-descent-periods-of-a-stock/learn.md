## Pattern

A single scan that keeps a running count: how many periods end on the day just read.

## Key insight

Count periods by their last day. When a price is exactly one below the day before, every period that ended the day before grows by this day, and the day alone is new. So the count goes up by one. On any other day it goes back to 1.

## Questions that lead there

1. Show `question`. Can you name all five periods in this list?
2. How would you count them with no cleverness at all? Show `every-start`, then step through it.
3. In that picture, which days get read more than once? How bad is that when 100,000 days each fall by one?
4. Now pick one day and count only the periods that end on it. Which first days can they have?
5. Two periods end on a day priced 5, and the next day is 4. How many end on that next day?
6. What if the next day were 6, or 5 again, or 2? How many periods end there?
7. So what do you need to remember from one day to the next? Show `by-last-day`, then step through it.
8. Why does no period get counted twice?
9. What happens if any fall makes the count grow? Show `any-fall`, then step through it.
10. How big can the total get?

## Traps

- **Letting any fall count.** Ask what the rule says about a fall of four. Let them run `any-drop-trap`: that code gives 4, and the answer is 3.
- **Going back to 0 instead of 1.** The single day is lost. Let them run `lone-day`: it gives 0, and the answer is 1.
- **Letting an equal price through.** Testing only for a fall of 0 or 1 counts flat days. Let them run `flat-run`: it gives 10, and the answer is 4.
- **Accepting a change of one either way.** Using the absolute difference counts rises. Let them run `rising-run`: it gives 21, and the answer is 6.
- **Adding a run only when it breaks.** A run that reaches the last day is never added. Let them run `two-steps-down`: it gives 0, and the answer is 3.
- **A total that is too small a type.** In C++ or Java, a 32-bit total overflows on `full-descent`.

## Prerequisites

- Arrays and a single pass over them.
- What a 32-bit integer can hold, and which type holds more.
