## Pattern

One pass over a range of positions, counting the items that pass a test.

## Key insight

Two letters settle a word: the one it starts with and the one it ends with. The letters between them never change the answer, so a word costs two reads however long it is.

## Questions that lead there

1. Show `question`. Which rows are in the range? Is the row at `right` one of them?
2. Take one word from the range. What does the rule ask about it?
3. Which letters of the word did you need to answer that? Could any other letter change your answer?
4. So what do you do at each position? Show `walk`, then step through it.
5. Before the last step, ask: `tree` ends with a vowel. Does it count?
6. What happens with a word of one letter, such as `a`? Do you need an extra rule?
7. What if we tested only how a word starts? Show `start-only`, then step through it.
8. Which position should the loop use last? Show `stops-short`, then step through it.
9. How much work is one word, and how many words are there?

## Traps

- **Testing only the start.** Ask: "Does the word also need to end with a vowel?" Show the wrong turn that tests only the start, then let them run `starts-only-trap`.
- **Testing only the end.** Ask: "Does it matter what the word starts with?" Let them run `ends-only-trap`.
- **Stopping before right.** Ask: "Is the word at right in the range?" Show the wrong turn that stops early, then let them run `last-word-trap`.
- **Reading a second letter of a one-letter word.** Ask: "How many letters does this word have, and which ones do you read?" Let them run `one-vowel-letter`.

## Prerequisites

- Reading a letter of a string by its position, including the last one.
- Looping over a range of positions that includes both `left` and `right`.
- Counting matches in a loop.
