## Pattern

Split a text into words, change each word by looking only at its last letters, then join the words again.

## Key insight

The three endings have different last letters, so at most one matches a word. One round of checks per word is enough, as long as a letter is left before the ending.

## Questions that lead there

1. Show `question`. Which words changed, and what did each one lose?
2. To change "quickly", what do you need to know about "walking" or "then"?
3. Which letters of a word do you look at to know whether it ends with "ing"?
4. Could one word end with two of these endings? Compare the last letter of each ending.
5. What would it cost to edit the old text in place, and slide the rest along after each removal? What could you build instead?
6. So what do you do with one word, and when can you stop checking it? Show `check-endings`, then step through it.
7. What should happen to the word "ed"? How many letters come before the ending? Show `only-an-ending`, then step through it.

## Traps

- **Removing the whole word.** Ask: "How many letters come before the ending in 'ed'?" Let them run `example-2`.
- **Treating the ending as a set of letters.** Ask: "Does 'ed' mean e and d in any order, or those two letters together?" Let them run `need-trap`, then show the picture that removes single letters from "need", and step through it.
- **Checking a word again after removing an ending.** Ask what "singing" should become, and how many endings a word may lose. Let them run `example-3`.

## Prerequisites

- Strings: length, and taking the first letters of a word.
- Splitting a text at its spaces, and joining the pieces again.
