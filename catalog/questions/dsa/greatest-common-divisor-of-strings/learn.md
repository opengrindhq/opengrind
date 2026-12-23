## Pattern

One comparison to see whether an answer exists, then Euclid's algorithm on the lengths to find how long it is.

## Key insight

Some string divides both exactly when joining them in either order gives the same text. The longest one then has the greatest common divisor of the two lengths as its length.

## Questions that lead there

1. Show `question`. Can you find a string that fills both rows exactly? Is there a longer one?
2. If a string divides both, where in `str1` can you read it off? So what is the only thing left to find?
3. How would you find it with no cleverness? Show `every-length`, then step through it. Why does each red length fail?
4. Suppose one string builds both. What does `str1` followed by `str2` look like? And the other order? Show `orders-match`, then step through it.
5. ABAB and ABA start the same way. Does any string divide both? Show `shared-start`, then step through it.
6. The orders match. What do you know about the start of the longer string?
7. Cut the shorter string off the front. Must a string that fills both also fill what is left?
8. What do you do with the two pieces you have now, and when do you stop? Show `cut-down`, then step through it.
9. What does the code need to keep: the pieces, or only their lengths?

## Traps

- **Returning the shared start.** Ask whether the shared start fills each string exactly. Let them run `prefix-not-divisor`.
- **Trusting the lengths alone.** Ask what the lengths say about the letters. Let them run `same-length-mismatch`.
- **Returning the shorter string.** It has to fill the longer one too. Let them run `example-1`.

## Prerequisites

- Joining strings, and taking the first few letters of one.
- The remainder of a division.
