## Pattern

One pass over a string with two positions: one where a token starts, one that finds its end.

## Key insight

A token starts only at a character that isn't a delimiter. Pass every delimiter first, and an empty token can never appear.

## Questions that lead there

1. Show `question`. Why are there three tokens here, though the text has four delimiters?
2. What is the most direct way to get the first token out? And the one after it?
3. Show `cut-front`, then step through it. What does each cut do to the characters it doesn't need yet?
4. How many characters would be copied for a text of 100,000 delimiters?
5. What would we have to remember, so that nothing is copied?
6. We are at some character. What are the two cases, and what do we do in each?
7. Where does a token stop? Is a delimiter the only thing that can stop it?
8. Show `scan`, then step through it. At the two delimiters side by side, why does no empty token come out?
9. After a token, where should `i` go, and why is it safe never to go back?
10. How many times can one character be looked at? What does one look cost?

## Traps

- **Keeping empty pieces.** Ask what stands between two commas in a row. Let them run `consecutive-delimiters`.
- **Splitting at the whole delimiter string.** Ask whether a lone comma splits the text. Let them run `mixed-delimiter-set`.
- **Losing the last token.** Ask what ends a token when no delimiter follows it. Let them run `no-delimiter-present`.
- **Returning an empty token for a text with only delimiters.** Let them run `only-delimiters`.

## Prerequisites

- Reading a string by position, and taking a slice of it.
- A loop inside a loop that shares its position with the outer one.
