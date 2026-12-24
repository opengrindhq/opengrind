## Pattern

Two pointers from opposite ends, used once on each word, while one walk over the line finds where the words end.

## Key insight

Reversing a word makes its first and last characters trade places, so one swap finishes both. Then the next pair inside does the same. A space or the end of the line shows where a word ends.

## Questions that lead there

1. Show `question`. Which characters moved, and which stayed where they were?
2. How would you reverse one word with no cleverness at all? Show `add-to-front`, then step through it.
3. What do the orange boxes count? What happens to them when a word gets longer?
4. Look at `hey!`. Where does its first character belong? Which character is there now?
5. So what single action finishes both of them? Show `swap-ends`, then step through it.
6. When is a word finished? Try four characters, then three, then one.
7. The swaps need both ends of a word. How can one walk over the line find them? Show `find-words`, then step through it.
8. What closes the last word, when no space comes after it?
9. How many times can one character be swapped? What does that say about the time?

## Traps

- **Reversing the whole line.** Ask where the last word ends up. Let them run `two-words-plain`.
- **Forgetting the last word.** Ask what closes a word that has no space after it. Let them run `one-long-word`.
- **Swapping past the middle.** Ask what happens to a pair that is swapped twice. Let them run `one-long-word`.
- **Starting the next word on the space.** Ask which position comes right after the space. Let them run `two-words-plain`.
- **Ending a word at a dash or a digit.** Ask whether the dash belongs to the word it sits in. Let them run `dash-and-digits`.

## Prerequisites

- Strings and lists, and reading a character by its position.
- Swapping two values.
- A loop over positions, with one variable that remembers an earlier position.
