## Pattern

Read the text once, close a word at every character that isn't a letter, and count the words in a hash map.

## Key insight

A word is a run of letters, so anything that isn't a letter ends it. With the text in lower case first, every spelling of a word reaches the same count.

## Questions that lead there

1. Show `question`. Which boxes belong to words, and which only separate them?
2. Say you lowercase the paragraph and cut it at the spaces. What does each piece still carry?
3. Show `cut-at-spaces`, then step through it. Why does every count stay at 1?
4. How does the statement define a word? So what should end one?
5. You read one character at a time. What do you do with a letter? What do you do with anything else?
6. What happens when a comma is followed by a space? How many words does that close?
7. Show `count-words`, then step through it. Why is `The` skipped when the banned word is `the`?
8. The paragraph ends on a letter. What closes the last word?
9. The counts are ready. How do you find the answer in one more pass? Show `largest`, then step through it.

## Traps

- **Keeping capital letters.** Ask: "Are `Ball` and `BALL` one entry in your table or two?" Let them run `case-split-trap`.
- **Cutting only at spaces.** Ask: "Which word does `ball,` give you?" Let them run `punctuation-trap`.
- **Deleting the marks before cutting.** Ask: "What is left of `it's` when its apostrophe is gone?" Let them run `apostrophe-split`.
- **Checking the banned words before lowercasing.** Ask: "Is `HIT` in your banned set?" Let them run `banned-upper`.
- **Losing the last word.** Ask: "Which character closes a word at the very end?" Let them run `single-word`.

## Prerequisites

- Reading a string one character at a time.
- A hash map from a word to its count, and a set for membership.
