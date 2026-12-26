## Pattern

Divide and conquer: cut the string where no answer can lie, then solve each piece the same way.

## Key insight

A letter whose other case is nowhere in the string can't be in any nice substring. So every nice substring lies wholly on one side of that letter, and each side is the same question on a shorter string.

## Questions that lead there

1. Show `question`. Why is zZDd nice, and why can't the run start one letter earlier?
2. How would you find the longest one with no cleverness at all? Show `every-run`, then step through it.
3. In that run, Aa is nice too and as long as bB. Why does bB stay?
4. Show `one-lone-letter` with the string, then the lone letter. There is a G and no g. Could any substring that takes in the G be nice?
5. Which cells of the grid does that rule out? Now show what it rules out.
6. Where can the answer still be? What question do you ask of each side?
7. The whole string has an A as well as an a. Does that make the first a safe? Show `cut-pieces`, then step through it.
8. When can you stop cutting a piece and keep it whole?
9. Both sides give an answer of the same length. Which one do you return, and why?

## Traps

- **Collecting the letters only once.** Ask: "The a had an A in the whole string. Is that A still in this piece?" Let them run `partner-outside-run`.
- **The later one on a tie.** Ask: "If both sides give the same length, which one starts first?" Let them run `tie-trap`.
- **Some capitals and some small letters.** Ask: "Does every letter need its own other case, or is any mix enough?" Let them run `mixed-case-trap`.
- **Missing the last letter.** When trying every substring, ask: "Can a run end on the last letter of the string?" Let them run `trailing-pair-trap`.

## Prerequisites

- Taking a substring by its start and end.
- A set, for asking whether a letter is present.
- A function that calls itself on a smaller input.
