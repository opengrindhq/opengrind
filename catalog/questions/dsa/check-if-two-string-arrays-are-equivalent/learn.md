## Pattern

Two readers move along two sequences at once, and the piece boundaries in each sequence need not line up.

## Key insight

The pieces are only packaging. Once both lists are read as letters in order, the question is whether those letters match one for one. Each list keeps its own position, so the two can cut the text in different places and still be compared.

## Questions that lead there

1. If you joined each list, what would you compare?
2. Do the two lists need to have the same number of pieces to spell the same text?
3. When the first list is in the middle of a piece, what letter do you look at next?
4. What should happen when one list runs out before the other?
5. Can you compare letters as you go, without building the joined strings?

## Traps

- **Comparing piece by piece.** Ask whether the cuts have to be in the same places. Let them run `uneven-cuts`.
- **Requiring equal piece counts.** Ask whether cutting the same letters into more pieces changes the text. Let them run `uneven-counts`.
- **Forgetting the end check.** When one list finishes early, the other may still have letters left. Let them run `prefix-only`.

## Prerequisites

- Indexing into strings and lists.
- Keeping two positions in step while looping.
