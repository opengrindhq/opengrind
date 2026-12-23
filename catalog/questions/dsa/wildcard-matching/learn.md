## Pattern

Greedy matching of two strings, with the last star as the one place to go back to.

## Key insight

A later star can stop at every place it could have reached if an earlier star had taken more. So only the last star ever needs to take more letters.

## Questions that lead there

1. Show `question`. Which characters of the pattern leave no choice, and which one does?
2. How would you try every choice a star has? Show `every-stop`, then step through it.
3. Look down the last column. How many times was `b` tried there, and did the answer ever change?
4. How fast does this grow with 25 stars and 2,000 letters?
5. The second star is reached. If the first star took more letters, which new places could the second star stop at? Show `only-last-star`, then step through it.
6. So when a character doesn't match, which star should take one more letter?
7. What has to be remembered to go back? Show `last-star`, then step through it.
8. When a try fails partway through a piece, where must the text pointer go?
9. The text has run out. What may still be left in the pattern?

## Traps

- **A star that never gives back.** Ask: "What if the star has to stop earlier?" Let them run `greedy-star-trap`.
- **Stars at the end.** Ask: "What can a star match when the text has run out?" Let them run `trailing-star-trap`, then `empty-text-stars`.
- **Leftover pattern.** Ask: "When the text runs out, is the pattern always finished?" Let them run `two-stars-no-end`, then `single-mismatch`.
- **Leftover text.** Ask: "The pattern has run out and the text hasn't. Is the answer no yet?" Let them run `example-4`.

## Prerequisites

- Walking two strings with two positions.
- Recursion that tries each choice in turn.
