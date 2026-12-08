## Pattern

A running total that resets when it would overflow a limit. One pass, one number kept between steps.

## Key insight

Lines fill from the left. A letter stays on the current line while it fits, and otherwise starts the next line. The only state you need is the width of the line you are on.

## Questions that lead there

1. How many pixels does one line hold, and can a line be exactly full?
2. When a letter is added, what is the line's width now?
3. What decides whether the letter starts a new line?
4. What is the state when the new line starts, and what is the first line's count?

## Traps

- **Totals.** Ask whether a letter can be split across two lines. Let them run `total-is-not-the-answer`.
- **The exact fill.** Ask whether a line that reaches exactly 100 pixels still fits. Let them run `exact-fill-then-break`.

## Prerequisites

- Looping over a string and looking up values by letter.
- Keeping one running value and resetting it.
