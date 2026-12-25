## Pattern

A sliding window that counts, run twice. "Exactly k" is hard to count directly, so count "at least k" and subtract "at least k + 1".

## Key insight

A longer substring never loses a letter. So once a start has all five vowels and enough consonants, it works for every later end too. For each end, the starts that work are exactly the ones before `left`, and adding `left` counts them all in one step.

## Questions that lead there

1. Put up `question`. Does `aeiou` count here? Does `aeiouz`?
2. How would you check every substring? Put up `every-start` and step through it. What does one row of the grid hold?
3. At a red cell, why is it safe to stop and skip the longer ones?
4. When does that stop never come? How many substrings is that for 200,000 vowels?
5. Now ask for at least some number of consonants, not exactly k. A substring works. Add a letter at its end. Can it stop working?
6. So once a start works for one end, for which other ends does it work?
7. Put up `two-passes` and step through the first pass. Why does each step tint the rest of a row?
8. When left stops, why can't a start further right work for this end?
9. So how many starts work for one end, and what does the code add?
10. Some blue cells hold a consonant when k is 0. Which run of the same code would count just those?
11. Step through the second pass. What does the blue cell with no cross have that the crossed ones don't?
12. left and right only move forward. What does that say about the work in one pass?

## Traps

- **Stopping after the first count.** Ask: "Does aeioux count when k is 0?" Let them run `exact-k-trap`.
- **Adding one for each end.** Ask: "In aeiouaeiou with k equal to 0, how many substrings that count end at the last letter?" Put up the picture one-per-end and let them run `block-repeat`.
- **Forgetting a vowel.** Ask: "Does a substring with a, e, i and o but no u count?" Let them run `no-u-letter`.
- **Checking every substring.** Ask: "When the word is all vowels, does the inner loop ever stop early?" Let them run `large-vowel-stripe`.

## Prerequisites

- Two pointers that only move forward.
- Counting letters inside a window, and updating the counts at both ends.
