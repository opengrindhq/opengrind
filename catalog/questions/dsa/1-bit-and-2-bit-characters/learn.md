## Pattern

Decode a stream whose first symbol decides how long the next character is, then check where the decoding lands.

## Key insight

Only the walk from the left can say where the characters start. A 1 always takes the next bit with it, so the answer depends on where the walk lands, not on the bits near the end.

## Questions that lead there

1. What does the first bit of a character tell you about its length?
2. After one character, where does the next one start?
3. If you walk the whole list this way, where do you end up for a list that ends in a two-bit character?
4. Compare that with the final bit's index. What does a match mean?
5. Could you check the bit before the last one and be sure? Try a list with 1, 1 right before the final 0.

## Traps

- **Looking only at the bit before the end.** Ask: "Does the 1 before the final 0 start its own character?" Let them run `ones-pair-trap`.
- **Counting every 1.** Ask whether every 1 is the start of a character, or whether some are the second bit of one. Let them run `total-ones-trap`.
- **A list of one bit.** Ask what the code reads when there is nothing before the final bit. Let them run `lone-zero`.

## Prerequisites

- Indexing a list and moving forward by a variable amount.
- Reading a binary encoding, where a leading bit can set the length of what follows.
