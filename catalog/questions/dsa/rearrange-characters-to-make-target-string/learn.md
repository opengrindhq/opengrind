## Pattern

A frequency count. Count how many of each item you have, and how many one set needs. Divide the two, item by item. The item that is enough for the fewest sets decides.

## Key insight

Where a letter sits doesn't matter, only how many there are. Each letter of the target is enough for its supply divided by its need, rounded down. Every copy needs all of its letters, so the smallest of those results is the answer.

## Questions that lead there

1. Show `question`. What does one copy of the target use up?
2. How would you do it by hand, with scissors? Show `cut`, then step through the first copy.
3. Step on into the second copy. Which letter stops it, and could a different choice of letters have saved it?
4. What does this search do again and again when `s` is long?
5. Does it matter which `o` a copy takes? So what do we need to remember about `s`? Show `tally`, then step through it.
6. What do we need to know about the target?
7. `s` has two b. If nothing else ran out, how many copies could you make?
8. Now three o. How many copies are those enough for?
9. Show `limits`, then step through it. Ask for each result before it appears.
10. Three results. Which one is the answer, and why not the largest or the total?
11. Why can that many copies always be made?

## Traps

- **Charging a doubled letter once.** Ask: "How many a does one copy of aa use?" Let them run `repeated-letters-trap`.
- **Rounding up.** Ask how many copies of aaa ten a can finish. Let them run `ten-as-triple`.
- **Skipping a letter that isn't there.** Taking the smallest over only the letters the string has misses a zero. Ask what a missing w allows. Let them run `missing-letter`.
- **Dividing the two lengths.** Ask whether enough letters in total means the right letters. Let them run `example-3`.

## Prerequisites

- A loop over the characters of a string.
- Counting with a hash map or a fixed-size list.
- Whole-number division, and taking a minimum.
