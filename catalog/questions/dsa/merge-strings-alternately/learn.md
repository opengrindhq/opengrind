## Pattern

Two pointers moving in the same direction, one per word, taking one step each per round.

## Key insight

Both letters at one position share an index, so one loop covers both words. The longer word simply keeps going after the shorter one has run out, and the loop only needs to read letters that exist.

## Questions that lead there

1. If both words had the same length, how many rounds would you need?
2. What is the index of the last letter of each word?
3. What should happen in a round when one word has no letter at that position?
4. Could you add the leftovers at the end instead? What would that need you to know?
5. How do you make sure the loop never reads past the end of a word?

## Traps

- **Dropping the longer word's tail.** Ask what happens to the extra letters when one word is longer. Let them run `longer-first`.
- **Looping over one word only.** Ask whether the other word can be longer. Let them run `longer-second`.

## Prerequisites

- Indexing into a string, and its length.
- A loop that moves in step with an index.
