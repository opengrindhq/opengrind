## Pattern

One pass with a stack of standing letters: a letter goes on, and a star takes the top one off.

## Key insight

The nearest standing letter to a star is always the newest one still standing. So the letters can be kept on a stack, and the one a star takes is on top, with no search.

## Questions that lead there

1. Show `question`. Which letter does each star take?
2. The last star has another star right beside it. How did you find its letter?
3. Which star is the easiest to handle, and why is its letter always right beside it?
4. What if you cut that pair out and start again? Show `first-star-out`, then step through it.
5. Look at the tinted cells. What does each round read that an earlier round already read?
6. Now read the string only once. When a star arrives, which of the letters still standing is nearest?
7. After that letter goes, which one is nearest for the next star?
8. So at which end of the kept letters do you add and remove? What structure does that? Show `standing-letters`, then step through it.
9. When the string is over, how do you read the answer?
10. Would it do to walk left from each star in the string itself? Show `same-letter-twice`, then step through it.

## Traps

- **Cancelling a letter twice.** Ask: "The first star took the b. What is left for the second?" Let them run `double-star-trap`.
- **Cancelling the oldest letter.** Ask: "Which standing letter is nearest to the star?" Let them run `queue-trap`.
- **Searching from the front for every star.** It is correct but slow. Ask: "How much of the string does each round read again?" Let them run `letters-then-stars`.

## Prerequisites

- Strings and one pass over their characters.
- A list you can add to and take from at one end.
