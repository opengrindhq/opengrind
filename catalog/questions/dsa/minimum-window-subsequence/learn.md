## Pattern

Matching a subsequence while tracking the best start for each prefix of the pattern, in one pass over the text.

## Key insight

For a fixed end, the latest start gives the shortest piece. So each prefix of the second string needs only its latest start, and those starts can be carried forward letter by letter.

## Questions that lead there

1. Must the letters of the second string keep their order in the piece?
2. For one place where a piece could start, how do you find where it ends?
3. Does the first complete match always give the shortest piece?
4. For a fixed end, which start gives the shortest piece?
5. If you keep one start for each prefix, which prefix values must you update first, and why?

## Traps

- **Counting letters only.** Ask: "Does the order of letters in the second string matter?" Let them run `reversed-order`.
- **Taking the first full match.** Ask: "Could a later start finish sooner?" Let them run `first-match-long`.
- **Ties.** When two pieces have the same length, the one that starts further left wins. Let them run `tie-leftmost`.

## Prerequisites

- Subsequences: letters kept in order with gaps allowed.
- Scanning a string once while keeping small state.
