## Pattern

Two pointers moving in the same direction, one per word, taking one step each per round. Both are always at the same position, so one index does for both.

## Key insight

Letters that go into the answer together sit at the same index of their own word, so one loop covers both words. Let it run to the end of the longer word, and skip a word that has no letter there. The leftover letters then go in by themselves.

## Questions that lead there

1. Show `question`. Which letters go in first? Which come next?
2. Where does each of those pairs sit in its own word? So what could one loop count?
3. What should happen at a position where one word has no letter?
4. Show `walk`, then step through it. What does a grey place mean, and what does the brace at the answer hold?
5. After the shorter word ends, what puts the rest of the other word in? Is there any extra code for it?
6. How many times must the loop run? What if it counted the letters of `word1` only? Show `one-count`, then step through it.
7. What count works whichever word is longer? Show `longer-count`, then step through it.
8. How many times is each letter handled, and what does that cost?

## Traps

- **Dropping the longer word's tail.** Pairing with zip stops at the shorter word. Ask what happens to the extra letters. Let them run `longer-first`.
- **Counting the positions of word1 only.** Ask whether the other word can be longer. Let them run `swapped-lengths`.
- **Reading a letter without checking that it is there.** Ask what word2 holds at position 2 when it has two letters. Let them run `longer-first`.

## Prerequisites

- Indexing into a string, and its length.
- A loop that counts positions from 0.
