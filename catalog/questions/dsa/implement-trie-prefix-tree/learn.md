## Pattern

Store the words by their letters, so that words that start the same share one path.

## Key insight

A start of a stored word is any path of letters that exists, and a stored word is a path whose last node is marked as a word's end. Both questions are one walk, as long as the text asked about, however many words are stored.

## Questions that lead there

1. Show `question`. What does each call ask, and what must the trie remember between calls?
2. What is the plainest way to remember the words? Show `scan`, then step through it.
3. To answer one starts-with question that way, how many stored words do you read? What if 30,000 words are stored?
4. Could you store the answers ahead of time? Show `sets`, then step through it.
5. Now each question is one lookup. What does an insert of a 2,000-letter word cost in this version?
6. Look at "cat" and "ca" in the set of starts. What do they share? Show `letters` up to the first insert.
7. If you follow c, then a, from the root and stop, what have you found? Step to the starts-with call.
8. Search for "ca" follows the same two letters. Why is its answer false before "ca" is inserted, and true after? Step to the end and watch the a node.
9. What does one call cost now, in terms of the text's length?

## Traps

- **No mark where a word ends.** Ask: "You inserted apple. Is app stored?" Let them run `prefix-not-word`.
- **Answering starts-with as if it were search.** Ask whether a longer word counts as starting with the prefix. Let them run `starts-with-trap`.
- **A start stored twice.** In the sets version, ask what happens to "c" when "ca" is inserted after "cat". A set keeps it once.

## Prerequisites

- Maps or arrays looked up by a letter.
- Following a path one step at a time.
