## Pattern

Build an answer from one simple shape, then mend the shape for the lengths where it fails.

## Key insight

Join equal letters into pairs. A count is odd exactly when one letter is left without a partner. For an odd length, one letter can fill the whole string. For an even length, one letter fills all but one place, and one extra letter fills the last.

## Questions that lead there

1. Show `question`. What is one valid string for `n = 1`? For `n = 3`?
2. If you join equal letters into pairs, what do you see when the count is odd? Show `odd-length`, then step through it.
3. For which lengths does one repeated letter always work?
4. Now the length is even. How many letters are without a partner? Show `even-length` and step to its red row.
5. What is the smallest change that gives `a` an odd count? Step once more.
6. The string is now one letter short. Why can't another `a` go in the last place? Step to the end.
7. Do the two counts still add up to `n`, for every even length? Try `n = 2`.
8. Would two equal halves work as well? Show `two-halves`, then step through it.

## Traps

- **One letter for every length.** Ask: "What is the count of that letter when the length is even?" Let them run `even-length-trap`.
- **Two equal halves for an even length.** Ask: "Is half of 12 odd?" Let them run `twelve`.

## Prerequisites

- Building a string by repeating a letter.
- Odd and even numbers.
