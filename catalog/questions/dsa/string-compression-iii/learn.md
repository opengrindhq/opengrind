## Pattern

Run-length encoding in one pass: count equal neighbours, write the count, and carry on from where the count stopped.

## Key insight

A chunk stops at a different letter, at the end of the word, or when it holds nine letters. The next chunk always starts at the first letter not yet used. So a long stretch splits by itself.

## Questions that lead there

1. Show `question`. Which letters of the word became the first two characters of the result? Which became the next two?
2. The statement removes letters from the word. How could you remember what is used without removing anything?
3. Where does a chunk start, and what do you have to remember about it?
4. When does the count stop? Show `count-letters`, then step through it.
5. The last chunk has no different letter after it. What ends it?
6. What should happen when nine letters are counted and the next one is the same? Show `split-at-nine`, then step through it.
7. The tenth `x` starts a new chunk. Did the code need a special case for that?
8. What would be written without the limit? Show `no-limit`, then step through it.
9. There are two loops, one inside the other. How many times is each letter counted?
10. How long can the result be, compared with the word?

## Traps

- **Leaving out the limit.** Ask: "How many digits may one count have?" Let them run `ten-capped`.
- **Stopping at eight.** Ask: "Do nine equal letters fit in one chunk?" Let them run `nine-exact`.
- **Letting a tenth letter in.** This is the other way to be off by one. Ask: "The count is nine. May the loop take one more?" Let them run `ten-capped`.
- **Losing the last chunk.** Code that writes a chunk only when the letter changes never writes the last one. Let them run `abba`.
- **Counting a letter over the whole word.** Equal letters that are apart belong to different chunks. Let them run `pairs`.

## Prerequisites

- Reading a string from left to right with an index.
- Counting equal neighbours.
