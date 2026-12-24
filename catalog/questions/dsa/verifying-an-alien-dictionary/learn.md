## Pattern

Look up each letter's place in the custom order, then compare each word with the one after it.

## Key insight

The first letters that differ decide a pair, and their places in the order say which word goes first. If no letter differs, the longer word must not be first. When each word goes before the next or equals it, the whole list is sorted, so no other pair needs a check.

## Questions that lead there

1. Show `question`. Look at rate and race. Where do they first differ, and which of those two letters is earlier in this order?
2. How could you compare two letters without searching the order each time?
3. What is the simplest check for the whole list? Show `every-pair`, then step through it.
4. How much of a pair do you have to read? Show `first-difference`, then step through it.
5. If rat goes before rate, and rate goes before race, do you have to compare rat with race?
6. So which pairs are left to check? Show `neighbours`, then step through it. Ask why each crossed pair is safe to skip.
7. What if one word ends and no letter has differed? Show `word-runs-out`, then step through it.
8. What should happen when two neighbouring words are equal?

## Traps

- **Accepting a longer word before its own start.** Ask: "No letter differs here. Which word should go first?" Let them run `deep-prefix`.
- **Treating every shared start as out of order.** Ask: "The shorter word is first. Is that wrong?" Let them run `prefix-first`.
- **Using the usual alphabet.** Ask: "Which letter comes first in this order?" Let them run `reversed-alphabet`.
- **Looking only at first letters.** Ask: "What if the first letters match?" Let them run `first-letter-trap`.
- **Reading on after the first difference.** Ask: "Can a later letter change the result?" Let them run `later-letters-ignored`.
- **Rejecting equal words.** Let them run `equal-pair`.

## Prerequisites

- Comparing strings letter by letter.
- A lookup table from each letter to a number.
