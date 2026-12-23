## Pattern

A tree of letters (a trie, or prefix tree) that keeps the answer on every node, so a lookup is one step and only an update does work.

## Key insight

Finishing a text raises one count. Only the lists on that text's own path can change, so each node can keep its best three sentences ready.

## Questions that lead there

1. Show `question`. Why does the second `i` give a different answer from the first?
2. What is the plainest way to answer after each character? Show `scan`, then step through it.
3. With a million stored sentences, how many does one character read that way?
4. When does the answer for the typed text "in" change? Which finished texts can change it?
5. So where could we keep the answer for "in", ready to return? What about the answer for "i"?
6. Sentences that start the same share those letters. Show `lists`, and step through the four stored sentences.
7. "ink" is dropped from the `i` node. How could it ever come back? Step on to see it.
8. Why are three sentences on a node enough to rebuild its list after a `#`?
9. Now type. Show `walk`, then step through it. How many sentences does each character read?
10. After "is" finds no node, what must happen to every character until `#`?

## Traps

- **Breaking ties by the order of storing.** Ask which of two equal counts comes first. Let them run `tie-needs-text-order`.
- **Resetting a finished text to one.** A text typed again adds to its count. Let them run `hash-adds-count`.
- **Returning every match.** At most three go back. Let them run `four-matches`.
- **Staying on the last good node.** Ask what "is" should return, then what the next character should return. Let them run `four-share-a-letter`.
- **Listing a sentence twice.** Ask what happens when the finished sentence is already in the list. Let them run `moon-session`.

## Prerequisites

- A map from strings to counts.
- Sorting by two keys: the count first, then the text.
- Following a path of letters down a tree, as in `implement-trie-prefix-tree`.
