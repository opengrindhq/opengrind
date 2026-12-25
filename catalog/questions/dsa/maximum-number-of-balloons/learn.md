## Pattern

A frequency count. Count how many of each item you have, then divide by how many one set needs. The item that allows the fewest sets decides.

## Key insight

Where a letter sits doesn't matter, only how many there are. Each letter alone is enough for its count divided by what one copy needs, rounded down. Every copy needs all five letters, so the smallest of those results is the answer.

## Questions that lead there

1. Show `question`. What does one copy of the word use up?
2. How would you do it by hand, with scissors? Show `cut`, then step through the first copy.
3. Step on into the second copy. Which letter stops it, and could a different choice of letters have saved it?
4. What does this search do again and again on a long text?
5. Does it matter which `l` a copy takes? So what do we need to remember about the text? Show `tally`, then step through it.
6. The text has two b. If nothing else ran out, how many copies could you make?
7. Now three l. How many copies are those enough for?
8. Show `limits`, then step through it. Ask for each row before it appears.
9. Five results. Which one is the answer, and why not the largest or the total?
10. Why can that many copies always be made?

## Traps

- **One of each.** Ask: "How many l does one copy need?" Let them run `one-letter-short`.
- **Halving everything.** Ask which letters appear twice in the word. Let them run `exact-word`.
- **Rounding an odd count up.** Ask how many pairs three o make. Let them run `two-words-mixed`.
- **Skipping a letter that isn't there.** Taking the smallest over only the letters that were counted misses a zero. Ask what a missing n allows. Let them run `missing-n`.

## Prerequisites

- A loop over the characters of a string.
- Counting with a hash map or a fixed-size list.
- Whole-number division, and taking a minimum.
