## Pattern

Counting with a map: one pass gives every different item its count, and a second look at the counts answers the question.

## Key insight

Equal words share one entry in the table. So one pass gives every word its full count, and the repeated words are those with a count above one.

## Questions that lead there

1. Show `question`. Which boxes belong to the substring, and is the box at `end` one of them?
2. The text goes on after `end`. What is the last word of the substring?
3. There are two spaces together inside the range. Do they make an extra word?
4. With the words in a list, how would you check whether one word repeats? Show `compare-all`, then step through it.
5. Which rows of that grid told us nothing new?
6. What could you remember about the words already read, so you never go back to them?
7. What happens to that record when a new word comes, and when an old one comes again? Show `count-once`, then step through it.
8. The counts are complete. Which words go in the answer, and why is each listed only once?
9. In what order does the table hold them, and what does the question ask for? Show `keep-repeats`, then step through it.
10. What goes wrong if the code also takes the box at `end`? Show `one-too-many`, then step through it.

## Traps

- **Taking one character too many.** Ask whether that position belongs to the substring. Let them run `end-letter-trap`, and show the picture of the box at the end.
- **Splitting at every single space.** Ask what lies between two spaces that sit together. Let them run `padded-words`.
- **Leaving out a word the range cuts.** Ask what is left inside the range when it stops in the middle of a word. Let them run `pear-cut`.
- **Counting the whole text.** Ask which words the question wants counted. Let them run `middle-dupes`.
- **Returning the repeats in the order met.** Ask what order the question wants. Let them run `zebra-order`.

## Prerequisites

- Taking part of a string by its start and end index.
- Storing and reading a value by a key in a map.
- Sorting a list of strings.
