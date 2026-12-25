## Pattern

A hash map for each direction, to check that the letters of two strings pair up one to one.

## Key insight

A word can break the renaming in two ways: one pattern letter becomes two letters, or two pattern letters become one. A map from pattern letters catches only the first. A map from word letters back to the pattern catches the other.

## Questions that lead there

1. Show `question`. Pick one word. What would make it a renaming of the pattern?
2. Can one position on its own ever rule a word out? What about two positions together?
3. Take two positions. If the pattern has the same letter at both, what must the word have? And if its letters differ?
4. Show `every-pair`, then step through it. Which pair rules out each word that fails?
5. When a pattern letter comes back, what would you like to have written down?
6. Is that enough? Show `one-way`, then step through it. Which word is kept by mistake, and what do the two red entries share?
7. What question can't that map answer without a search? What would you keep to answer it?
8. Show `two-way`, then step through it. Which map refuses the second word, and which refuses the third?
9. What must happen to the maps when a new word starts?

## Traps

- **Checking one direction only.** Ask: "Can two pattern letters become the same letter?" Let them run `shared-target-trap`.
- **Comparing counts of letters.** Ask: "Do the repeats have to sit in the same places?" Let them run `distinct-count-trap`.
- **Refusing a letter the second time.** Ask: "May a repeated pattern letter meet the same letter again?" Let them run `strict-repeat-trap`.
- **Keeping the maps from the last word.** Ask: "Does what a letter became in one word matter in the next?" Let them run `example-1`.

## Prerequisites

- Hash maps: writing down a value for a key and looking it up.
- Reading two strings together, position by position.
