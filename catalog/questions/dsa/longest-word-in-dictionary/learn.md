## Pattern

Sort so that every word comes after the shorter words it depends on, then settle each word with one lookup in a hash set.

## Key insight

If the word without its last letter is buildable, all the shorter prefixes are already in the list. So that one word is the only thing to check, as long as it was decided first. Alphabetical order makes sure it was.

## Questions that lead there

1. Show `question`. Which of these words are buildable, and what stops the others?
2. How would you check one word with no cleverness at all? Show `every-prefix`, then step through it.
3. Which searches were made for `cat`, and which for `car`? What was repeated?
4. Suppose you already know that `ca` is buildable. What is left to check for `car`?
5. Is it enough that the shorter word is in the list? Look at `to` and `top`.
6. In what order should the words be decided, so that the shorter word is always ready?
7. Where does a prefix stand next to the words that extend it in a printed dictionary? Show `walk`, then step through it.
8. When `cat` turns out buildable, why does `car` stay the best?

## Traps

- **Looking for the shorter word in the list, not among the buildable ones.** Ask: "Does the shorter word need anything itself?" Let them run `parent-only-trap`.
- **Keeping the first longest word in the order given.** Ask which word should win a tie. Let them run `tie-input-order-trap`.
- **Letting a later word of the same length replace the best.** Ask what the sorted order says about the word already held. Let them run `example-2`.
- **Sorting by length alone.** Ask what happens to two words of one length. Let them run `example-4`.
- **Forgetting the one-letter words.** Ask what a single letter needs before it counts. Let them run `single-letter`.

## Prerequisites

- Strings, and taking off the last letter.
- Hash sets, and looking a word up in one.
- Sorting strings alphabetically.
