## Pattern

Rewrite each item into one canonical form, then count the distinct forms.

## Key insight

Two strings can look different and still mean the same thing. Once each address is rewritten to where its mail really goes, equal results mean the same mailbox, and counting distinct results is enough.

## Questions that lead there

1. Which parts of an address change where its mail goes, and which parts do nothing?
2. If a dot never matters in the local name, what does `a.b.c` become?
3. When a plus sign appears, which characters are kept and which are dropped?
4. Does the domain ever change? What happens if you strip its dots too?
5. How could you count the different results without comparing every pair?

## Traps

- **Cutting at the last plus sign.** Ask which plus sign starts the ignored part. Let them run `plus-twice-trap`.
- **Removing dots from the domain.** Ask whether `a.zone` and `az.one` are the same place. Let them run `domain-dot-trap`.

## Prerequisites

- Splitting a string on a character.
- Sets and their size.
