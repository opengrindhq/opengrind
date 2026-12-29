## Pattern

A hash map from a key shared by equivalent items to how many there are, with the counts multiplied for independent choices.

## Key insight

Two words are anagrams exactly when their letters, put in sorted order, spell the same key. So count the entries under each key once, and every phrase word gets its number of choices from one lookup.

## Questions that lead there

1. Show `question`. For the phrase word `xy`, which entries can you choose?
2. With no cleverness, how would you count the choices for one phrase word? Show `scan`, then step through it.
3. In `scan`, the third entry is a word already seen. Why does it count again?
4. The first phrase has 3 choices for each of its two words. How many ways is that, and why do you multiply? Show `combine`, one group at a time.
5. What does a phrase word with no match do to its phrase?
6. How many comparisons would the scan make for 100,000 entries and 100,000 phrase words?
7. The rows for `ab` and `ba` in `scan` were the same. What does a row depend on?
8. Can you turn a word into something that is the same for all its anagrams, and different for every other word?
9. What would you store for each key: the words, or something smaller? Show `count-keys`, then step through it.
10. Now how do you answer one phrase? Show `multiply`, then step through it.
11. Ten words with 100,000 choices each: how big does the product get, and when should you take the remainder?

## Traps

- **Counting different words instead of entries.** Ask how many choices one phrase word gets when its match appears three times. Let them run `duplicate-words`.
- **A key that only lists which letters appear.** Ask whether two words with the same letters are always anagrams. Let them run `same-letter-set`.
- **Adding the choices within a phrase.** Ask how many ways go with one fixed first word. Let them run `partial-miss`.
- **Using up an entry once it is chosen.** Ask whether the choice for one phrase word limits another. Let them run `repeated-phrase-word`.
- **Skipping a word with no match.** Ask what a word with no choices does to the product. Let them run `unknown-first`.
- **Taking the remainder only at the very end.** In a language with fixed-size integers the product overflows. Let them run `all-same-row`.

## Prerequisites

- Hash maps: adding to a count and reading one that may be missing.
- Sorting the characters of a string.
- Multiplying the numbers of independent choices.
