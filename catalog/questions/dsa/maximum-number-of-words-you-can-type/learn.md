## Pattern

Mark the broken keys once in a set, then look up each letter of each word and stop at the first broken one.

## Key insight

One broken letter rules out a whole word. The broken keys never change, so mark them once, and each letter needs one look instead of a search through all of them.

## Questions that lead there

1. Show `question`. Which of these words can be typed, and which letter rules the others out?
2. If the first letter of a word works, can we count the word? When can we?
3. How would you check one letter with no cleverness at all? Show `every-key`, then step through it.
4. In `up`, why is `p` never compared with anything?
5. How many comparisons does a letter that works cost? Did the broken keys change between letters?
6. What could we write down before reading the first word, so that one look is enough?
7. Show `marked-keys`, then step through it. What does each step look at?
8. What would that step cost with 20 broken keys?
9. The last word has no space after it. How does our loop make sure it is counted?
10. What did we save, and what do we still have to read?

## Traps

- **Testing a word only when a space follows it.** Ask: "What comes after the last word?" Let them run `last-word-counted`.
- **Checking only the first letter.** Ask: "Does the first letter decide the whole word?" Let them run `second-letter-broken`.
- **Taking one away for each broken letter.** Ask: "How many times can one word be ruled out?" Let them run `example-3`.
- **Counting different words only.** Ask: "What if the same word comes twice?" Let them run `example-4`.
- **Carrying a broken letter over to the next word.** Ask: "What do we know about a new word before reading it?" Let them run `broken-in-middle`.

## Prerequisites

- A loop inside a loop: every word, then every letter of it.
- Splitting a string at its spaces.
- What a set is, and that asking whether it holds an item is fast.
