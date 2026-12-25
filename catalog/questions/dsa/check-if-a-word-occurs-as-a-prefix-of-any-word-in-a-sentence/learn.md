## Pattern

Prefix check in order: compare the first letters of each word with a shorter string, and stop at the first word that agrees.

## Key insight

Only the first letters of a word decide, as many as the search word has. The words are met in order, so the first one that agrees is the answer, and no word after it can change that.

## Questions that lead there

1. Show `question`. Which word would you return, and what did you look at to decide?
2. How can you tell where each word starts in the sentence?
3. How many letters of a word do you need to compare? What does one different letter tell you?
4. So how do you go through the sentence? Show `inside`, then step through it.
5. What if a word has fewer letters than the search word?
6. Once one word agrees, do you need to read the rest? What do you return if none agrees?
7. Which parts of this could your language do for you? Show `listed`, then step through it.
8. What if we asked whether the word contains the search word? Show `anywhere`, then step through it.
9. What if we stored the answer and kept reading? Show `overwrite`, then step through it.
10. How much time does each way take, and which one needs extra space?

## Traps

- **Looking anywhere in the word.** Ask: "Where in the word does the search word have to start?" Show the picture of the search at every place, then let them run `substring-trap`.
- **Going on after the first.** Ask: "Can a later word change the answer?" Show the picture of the replaced answer, then let them run `last-match-trap`.
- **Accepting a short word.** Ask what happens when the word runs out of letters before the search word does. Let them run `qqq-at-the-end`.
- **Numbering from 0.** Ask what number the first word has. Let them run `one-word-match`.

## Prerequisites

- Reading a letter of a string by its position.
- Splitting a string at its spaces.
- Returning from inside a loop.
