## Pattern

Dynamic programming over words, shortest first: each word's longest chain is built from the stored answers of its possible parents.

## Key insight

The word before a word in a chain is that same word with one letter deleted. So a word of L letters has at most L possible parents. Make each one and look it up in a table, instead of searching the list.

## Questions that lead there

1. Show `question`. What chains can you see, and which is the longest?
2. Which words could come just before `ion`? If you knew the longest chain ending at each of them, what would you know about `ion`?
3. In what order should the words be handled, so that those numbers are always ready?
4. How would you find a word's parents with no cleverness at all? Show `every-pair`, then step through it.
5. How many cells is that for 1,000 words, and how many of ours turned green?
6. Given only the word `lion`, could you write down every possible parent without looking at the list?
7. How do you then check which of those are in the list? Show `remove-letter`, then step through it.
8. At `ion`, two parents are found. Which one do you follow, and why can the other be forgotten?
9. The last word handled is `tiger`. Why is its number not the answer?

## Traps

- **Deleting only the last letter.** Ask: "Which letter was added to b to make cb, and where does it sit?" Let them run `front-insert-trap`.
- **Comparing only neighbours in the sorted list.** Ask: "Can a word of the same length sit between two links of a chain?" Let them run `skip-a-same-length-word`.
- **Returning the last word's number.** Ask which word the longest chain ends at in `example-4`.

## Prerequisites

- Sorting by a key, such as length.
- Hash tables that map a word to a stored value.
- Deleting one character from a string.
