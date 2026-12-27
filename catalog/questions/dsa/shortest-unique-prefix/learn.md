## Pattern

Sort strings so that words that start alike stand together, then compare only the ones side by side.

## Key insight

In alphabetical order, every word between two words shares at least the letters those two share. So a word's longest shared prefix is always with the word just above it or just below it, and its answer is one letter longer.

## Questions that lead there

1. Show `question`. Why is one letter enough for `kiwi`, but not for `plum`?
2. Take `plum` alone. What would you find out about each other word? Show `every-pair`, then step through it.
3. In one row of the grid, which number decides the answer? Why add one to it?
4. How many comparisons is that for 3,000 words?
5. Which words would you like to have beside `pear`, so you could skip the rest? What order puts them there?
6. Show `between-words` up to the two words apart. What can you say about the word between them? Then show the rest.
7. So how many comparisons does each word need? Show `neighbours`, then step through it.
8. Which cells of the grid are crossed out, and why is it safe never to fill them?
9. The words have moved. How does each answer get back to its own place?

## Traps

- **Looking only at the word above.** Ask: "Could the word below share more?" Show the picture of checking only the word above, then let them run `next-neighbour-trap`.
- **Returning answers in alphabetical order.** Ask which word the first answer belongs to. Let them run `example-1`.
- **Returning only the shared letters.** Ask whether another word still starts with that prefix. Let them run `two-words-share-one`.
- **Reading past the ends of the list.** The first word has none above it and the last has none below. Ask what happens with one word, and let them run `single-word`.

## Prerequisites

- Sorting, and what alphabetical order compares first.
- Walking two strings letter by letter until they differ.
