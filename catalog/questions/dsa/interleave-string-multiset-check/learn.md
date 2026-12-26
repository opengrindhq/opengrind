## Pattern

Compare two groups of letters by how many of each they hold, not by where each letter sits.

## Key insight

The order of the letters doesn't matter, only how many times each one is used. Keep one count for each letter. Add one for each letter of `a` and `b`, and take one away for each letter of `c`. A missing letter leaves its count above zero, and an extra letter leaves its count below zero. So `c` matches exactly when every count ends at zero.

## Questions that lead there

1. Show `question`. Does the order of the letters in `c` matter? What does?
2. What could you do to both sides so that the order is no longer in the way?
3. Show `sorted`, then step through it. Why does sorting never change the answer?
4. What does sorting work out that the question never asks for?
5. What do you need to know about each letter? How many different letters can there be?
6. Show `match`, then step through it. Why do `a` and `b` add to the same counts, and why does `c` take away?
7. Show `differ`, then step through it. What does a count above zero say about `c`? And one below zero?
8. In `differ`, `c` has the right length. Why is that not enough?
9. Could you just compare which letters each side uses? Show `letter-set`, then step through it. What did the sets forget?

## Traps

- **Comparing only lengths.** Ask: "Two different strings can have the same length. What else must match?" Let them run `length-trap`.
- **Comparing only which letters appear.** Ask whether a letter used twice in the first string must also be used twice in the third. Let them run `counts-trap`.
- **Rejecting the first string followed by the second.** Ask whether the statement says the order must change. Let them run `exact-copy-trap`.
- **Looking only for counts below zero.** Ask what count is left by a letter that the third string never uses. Let them run `missing-tail`.

## Prerequisites

- Strings, and reading them letter by letter.
- A list used as one count for each letter, found from the letter's place in the alphabet.
- Sorting the letters of a string.
