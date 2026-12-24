## Pattern

A hash map for each direction, to check that letters and words pair up one to one.

## Key insight

A pair can break the rules in two ways: a letter gets a second word, or a word gets a second letter. A map from letters to words catches only the first. A map from words back to letters catches the other.

## Questions that lead there

1. Show `question`. What would have to be true for this sentence to follow the pattern?
2. What can you rule out before you compare any letter with any word?
3. Take two positions. If their letters are the same, what must hold for their words? And if their letters differ?
4. Show `every-pair`, then step through it. Which two positions break the rule, and how many comparisons could 300 words take?
5. When a letter comes back, what would you like to have written down?
6. Is that enough? Show `one-way`, then step through it. Which two entries break a rule at the end?
7. What question can't that map answer without a search? What would you keep to answer it?
8. Show `two-way`, then step through it. Which map objects, and why does the other one stay silent?
9. Does the first map still matter? Show `changed-word` and step to the last pair.
10. When may you return true? Show `all-agree`, then step through it.

## Traps

- **Checking one direction only.** Ask: "Can two letters stand for one word?" Let them run `two-letters-one-word`.
- **Matching counts.** Ask: "There are as many different letters as different words, but do the repeats line up?" Let them run `same-count-wrong-order`.
- **Skipping the length check.** Ask what happens to letters with no word, or words with no letter. Let them run `fewer-words-than-letters` and `length-mismatch`.

## Prerequisites

- Hash maps: writing down a value for a key and looking it up.
- Splitting a string on spaces.
