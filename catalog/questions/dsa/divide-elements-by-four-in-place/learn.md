## Pattern

Updating an array in place: read a slot, work out its new value, write it back to the same slot.

## Key insight

A slot's new value depends only on its own old value. So the old value can be overwritten as soon as it has been used, and no second list is needed. The -1 rule is about the quotient, not the old value.

## Questions that lead there

1. Show `question`. Which slots became -1, and what did they hold before?
2. How would you do this without ever changing `arr` while you read it? Show `fill-second`, then step through it.
3. Why copy the values back at the end, and not just write `arr = result`?
4. How much extra memory does the second list take for 5,000 values?
5. After slot 1 has been divided, does any later slot need its old value?
6. So where can the new value go straight away?
7. Which numbers give 0 when divided by 4? Show `write-back` at its start and ask what row 0 holds.
8. Step through `write-back`. What are the three moves at each slot?
9. What if we asked whether the old value is 0? Show `zero-test`, then step through it.

## Traps

- **Testing the old value for 0.** Ask: "What is 3 divided by 4, keeping the integer part?" Let them run `one-to-three`.
- **Setting the cut-off one too high.** Writing -1 for values up to and including 4 is wrong, because 4 holds one full four. Let them run `two-elements`.
- **Rounding instead of dropping.** 3 divided by 4 is 0.75, which rounds up to 1. Let them run `quotient-edges`.
- **Changing the name, not the array.** Ending with `arr = result` in Python, Java or JavaScript leaves the caller's array as it was. Let them run `example-1`.

## Prerequisites

- Walking an array with an index.
- Integer division: what it keeps and what it drops.
