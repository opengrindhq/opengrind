## Pattern

One pass over a string that checks the link between each piece and the next, with a separate check for the link that wraps around.

## Key insight

Every link between two neighbouring words is at a space, so reading the string once finds them all. No list of words is needed. The wrap link, from the last letter back to the first, has no space, so it needs its own check.

## Questions that lead there

1. Show `question`. Put the two words around a ring. Which pairs of letters must match?
2. How would you check that with a list of words? What does the list cost, and which letters of each word do you really use?
3. What in the string itself tells you that one word ends and the next begins?
4. When you find that place, which two letters do you compare?
5. Three words around a ring have three links. How many spaces are there? Which link has no space? Show `walk`, then step through it.
6. What if a pair differs? Do you need to read the rest?
7. What if there is only one word, or only one letter?
8. Can the letter before or after a space ever be missing? Which rule of the question says so?
9. What goes wrong if you only check the spaces? Show `missing-wrap`, then step through it.
10. What goes wrong if you make every letter lowercase first? Show `case-blind`, then step through it.

## Traps

- **Missing the wrap link.** Ask: "Which word comes after the last one?" Let them run `trap-missing-wrap`.
- **Ignoring case.** Ask: "Does the question say B and b are the same letter?" Let them run `trap-case`.
- **Calling every one-word sentence circular.** Ask what a single word links to. Let them run `one-word-no-match`.

## Prerequisites

- Reading a character of a string by its position.
- A single pass over a string.
