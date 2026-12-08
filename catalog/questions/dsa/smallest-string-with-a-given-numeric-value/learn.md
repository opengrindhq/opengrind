## Pattern

Build the answer one position at a time, choosing the smallest value that still allows a valid completion.

## Key insight

Every letter starts at its minimum of 1, so only the spare value is free to place. Placing it as late in the string as possible keeps the earlier letters as small as possible, and each letter can hold at most 25 extra points.

## Questions that lead there

1. If every letter were 'a', what total would you get, and how far is that from k?
2. In dictionary order, which letter matters most: the first or the last?
3. If the last letter takes as much as it can, what is left for the others?
4. Could an earlier letter be made smaller by giving the spare value to a later one instead?
5. Once the last letter is set, what is the same problem for the rest of the string?
6. When does the spare run out, and what does every letter after that point look like?

## Traps

- **Giving the spare to the front.** Ask: "Which letter decides the order of two strings first?" Let them run `front-filled`.
- **Forgetting the 1 each letter keeps.** Ask: "If the last letter takes everything, what must the earlier letters still have?" Let them run `tight-sum`.

## Prerequisites

- Letters as numbers: `a` is 1, `z` is 26.
- Dictionary (lexicographic) order, and which position it is decided by.
