## Pattern

Store a collection once. Answer each query by comparing it with every stored item, and drop an item as soon as it can't match.

## Key insight

One letter change turns the search word into a stored word only when both have the same length and differ in exactly one place. Zero places is the word itself, and two is more than one change can fix. So a count of the places that differ decides each stored word.

## Questions that lead there

1. Show `question`. Why is the answer for `gote` true and the answer for `gate` false?
2. How could you answer a search by making words? Show `every-change`, then step through it.
3. What is the crossed cell in each row, and why must it be skipped?
4. How many words is that for a search word of 100 letters? How many words are stored?
5. So start from the stored words. Which ones can you skip without reading a letter?
6. Lay the search word over a stored word of the same length. What tells you that one change is enough? Show `lay-over`, then step through it.
7. When can you stop reading a word early, and why is that safe?
8. What does a count of zero mean? Should the search stop there?
9. Before showing it, ask what a search for `hold` returns. Show `only-itself`, then step through it.

## Traps

- **Accepting an exact match.** Ask: "What did you change?" Let them run `exact-match-trap`.
- **Returning false on meeting the search word itself.** Another stored word may still be one letter away. Let them run `stored-with-neighbour` if they check for the stored word before the loop, or `example-3` if they check inside it.
- **Ignoring the length.** Ask: "Can changing one letter add a letter?" Let them run `length-trap`.
- **Trying a letter's own value as a change.** That gives back the search word. Let them run `all-same-letters`.
- **Not reading the last letter.** A loop that ends one letter early misses a change there. Let them run `change-at-the-end`.

## Prerequisites

- Strings and reading a letter by its position.
- Looping over a list, and leaving a loop early.
- A hash set: a collection that says at once whether it holds a word.
- A small class whose methods share stored data.
