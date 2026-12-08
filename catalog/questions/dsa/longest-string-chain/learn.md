## Pattern

Settle the short words first, then let each longer word build on the best chain of the shorter words it extends.

## Key insight

A chain ends at some word, and the word just before that end is the same word with one letter removed. Sorting by length means every candidate parent is already settled when a word is handled. A word has at most 16 letters to remove, so each word needs only a handful of table lookups.

## Questions that lead there

1. If a chain ends at a word, what is the word just before it? How many words could that be?
2. Which words must be settled before you can decide the best chain for a longer word?
3. How do you find every shorter word that could be the parent, without comparing against every word?
4. Can two words of the same length ever sit next to each other in a chain? Why not?
5. What should you store for each word so that a longer word can reuse it?

## Traps

- **Adding a letter only at the end.** A letter can go anywhere in the word. Ask: "Which letter of cb was added to b, and where does it sit?" Let them run `front-insert-trap`.
- **Checking only neighbours in length order.** A chain can skip a word of the same length that sits between two links. Ask: "Must the words of a chain be next to each other in the sorted list?" Let them run `skip-a-same-length-word`.

## Prerequisites

- Sorting by a key, such as length.
- Dictionaries that map a word to a stored value.
- Deleting one character from a string.
