## Pattern

Counting substrings that meet a condition on letters, with two counts that must both hold. Count the substrings that meet the easier half of the condition, then take away the ones that meet the stricter half.

## Key insight

For a fixed right end, the valid left ends form a single run. Once a window has all five vowels and enough consonants, moving the left end right keeps it valid until one of those conditions breaks. So each right end adds one number: how many starts are valid. Taking "at least k" and "at least k + 1" leaves exactly "k".

## Questions that lead there

1. How many substrings does a word of 200,000 letters have? Which of them can you check one by one?
2. If a substring holds all five vowels and enough consonants, what happens to it when you add a letter on the right?
3. What happens to it when you remove a letter on the left?
4. For a fixed right end, are the valid left ends one unbroken run? Where does the run start and where does it end?
5. How would you get the number of substrings with exactly k consonants from two counts of "at least"?

## Traps

- **Counting at least k.** Ask what happens to a substring with more consonants than k. Let them run `exact-k-trap`.
- **Dropping a vowel.** Ask whether a substring with a, e, i and o but no u should count. Let them run `no-u-letter`.
- **Counting windows instead of starts.** Ask how many substrings end at each right end, not how long the window is. Let them run `block-repeat`.

## Prerequisites

- Sliding windows with a left and right pointer.
- Keeping counts of letters inside a window, and updating them on both ends.
