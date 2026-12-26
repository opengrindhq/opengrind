## Pattern

Two pointers from opposite ends, used once on each word, while one walk along the string finds where the words are.

## Key insight

A word reads the same both ways exactly when every letter equals its partner, the one equally far from the other end. Both partners are already in the string, so no reversed copy is needed.

## Questions that lead there

1. Show `question`. How many words are there? Which of them read the same both ways?
2. How would you check one word with no cleverness at all? What extra memory do the reversed copies take?
3. Read `level` backwards. Which letter comes first now? Which letter must it equal?
4. So which two letters would you compare first, and which two next? Show `pairs`, then step through it.
5. What tells you a word is finished? Try `level`, then `noon`.
6. In `run`, the first pair differs. Why is it safe to stop there?
7. How can one walk along the string tell where a word starts and where it ends? Show `gaps`, then step through it.
8. What ends the last word when no gap comes after it?
9. What would go wrong if you split the string at every single space instead? Show `empty-piece`, then step through it.
10. How many times is each character read? What is kept besides the string?

## Traps

- **Counting an empty piece.** Ask what lies between two spaces in a row. Let them run `double-space-trap`.
- **Comparing exact letters.** Ask whether Noon and noon should give the same answer. Let them run `case-trap`.
- **Leaving out one-letter words.** Ask how many pairs a one-letter word has. Let them run `single-letters`.
- **Treating only the space as a gap.** Ask what else can separate two words. Let them run `tab-separated`.
- **Losing the last word.** Ask what ends a word at the end of the string. Let them run `one-letter`.

## Prerequisites

- Reading a string by position.
- A loop inside a loop, where both move the same position forward.
- Turning a letter into lower case.
