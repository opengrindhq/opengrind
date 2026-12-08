## Pattern

A string where some characters stay fixed and the rest are rearranged among their own positions.

## Key insight

Only the letters move, so the work is about pairing letters from the two ends. When both ends hold letters, swap them. When one end holds a symbol, that end waits.

## Questions that lead there

1. Which characters have to stay exactly where they are?
2. If you ignore the symbols, what does the string look like?
3. Where does the first letter go, and where does the last one go?
4. What should happen when one end of the string is a symbol?
5. When can you stop?

## Traps

- **Reversing everything.** Ask: "Where does the dash go after a full reversal?" Let them run `reverse-whole-trap`.
- **Moving both indexes after a skip.** Ask: "If only the left end is a symbol, should the right end move too?" Let them run `symbol-at-one-end`.
- **Missing upper-case letters.** Ask: "Is B a letter?" Let them run `upper-case-trap`.

## Prerequisites

- Strings as arrays of characters.
- Two indexes that move toward each other.
