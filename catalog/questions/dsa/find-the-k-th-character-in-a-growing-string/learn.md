## Pattern

Halving: follow one position back through the doublings, in place of building the word.

## Key insight

Every letter comes from exactly one letter of the word before it. In the older half it is the same letter at the same index. In the newer half it is a copy from `index - half`, shifted once if the operation is 1. So one index and one count are enough.

## Questions that lead there

1. Show `question`. What does a 0 do to the word? What does a 1 do, and which letters does it leave alone?
2. Show `write-out`, then step through it. How many letters did we write to read one?
3. How long is the word after 20 operations? After 100?
4. In the last word, which half is the word above it, unchanged? Where does the other half come from?
5. Count positions from 0. Which letter of the word above was copied to index 6? What is the rule for any index in the newer half?
6. And if the index is in the older half, where was that letter before?
7. We don't know any of these letters yet. What must we remember on the way, so we can name ours at the end?
8. Show `trace-back`, then step through it. At which steps does the count go up, and why not at the others?
9. The last step stands on a 1, but the count stays the same. Why?
10. What letter do 26 shifts give? And 27?
11. How many steps does this take for 100 operations?

## Traps

- **Counting every 1, whichever half the letter is in.** Ask which letters a 1 leaves alone. Let them run `example-3`.
- **Using k itself as the index.** Ask what index the first letter has. Let them run `first-letter`.
- **Testing `index > half` and missing the first letter of the copy.** Ask at which index the copy starts. Let them run `second-letter`.
- **Not wrapping after z.** Ask what 27 shifts should give. Let them run `shifts-past-z`.

## Prerequisites

- Powers of two: a word that doubles `i` times has `2^i` letters.
- Counting positions from 0, and turning a count into a letter.
- The remainder, `%`, for counting that wraps around.
