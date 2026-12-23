## Pattern

A trie of the words spelled backwards, walked from the newest letter back through the stream.

## Key insight

Every match ends at the newest letter. If the words are stored last letter first, one walk from that letter tries every ending at once. It stops the moment no word ends with the letters read.

## Questions that lead there

1. Show `question`. After the third letter the answer is true. Where in the stream does the matching word end? Must it always end there?
2. How would you answer a query with no cleverness at all? Show `every-word`, then step through it. What does a `false` cost?
3. How many checks is that for 2,000 words and 40,000 letters?
4. Turn it round: which endings of the stream could be a word? How far back do you ever need to look?
5. Show `endings`, then step through it. At the second letter, no word ends in `e`. Why did we still look up `te`?
6. What would we have to know after one letter to stop there?
7. A trie answers "does any word start like this?" How would you make it answer "does any word end like this?" Show `build`, then step through it.
8. Where is `at` complete? What is below that node?
9. Show `walk`, then step through it. When does a walk stop, and what is the answer each time?
10. Why is it safe to stop when a letter has no node?

## Traps

- **Accepting only a node with nothing below it.** Ask: "The words are ab and b, and the letter b arrives. Is b a match?" Let them run `word-before-longer`.
- **Keeping one letter too few.** Ask: "How many letters does the longest word need, counting the newest?" Let them run `whole-word-at-end`.
- **Looking for a word anywhere in the stream.** Ask: "The word ab went by one letter ago. Does the stream still end with it?" Let them run `prefix-not-suffix`.
- **Running past the start of the stream.** Ask: "The word has four letters and only three have arrived. What happens?" Let them run `longer-than-stream`.

## Prerequisites

- Tries: one letter on each node, and a mark where a word is complete.
- Hash sets of strings, and what one lookup costs.
