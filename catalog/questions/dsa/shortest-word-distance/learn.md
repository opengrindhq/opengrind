## Pattern

One pass over the list, remembering where each word was last seen.

## Key insight

When you reach one word, its closest partner so far is the most recent occurrence of the other word. Any older occurrence is farther back, so two positions are all you keep.

## Questions that lead there

1. Show `question`. Which cat and dog are closest, and how did you find them?
2. How would you be sure, with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs is that for 30,000 words, half of them cats and half dogs?
4. Look at the first two cats. Can the first one ever be closer to a dog that comes after both?
5. You are reading left to right and reach a dog. Which cat behind it is nearest?
6. So what do you need to remember as you read? Show `one-pass`, then step through it.
7. A new cat arrives. What happens to the old one, and to the pairs it was still in?
8. The last cat comes after the last dog. When does that pair get measured?
9. What should happen before both words have been seen?

## Traps

- **Comparing the first occurrences.** Ask: "Where does each word first appear, and does that tell you where they sit closest?" Let them run `first-only-trap`.
- **Measuring at only one of the words.** Ask: "What happens when word1 comes after word2?" Let them run `order-trap`.
- **Measuring too early.** Position -1 means "not seen yet", and it is no place to measure from. Ask: "What gap do you get at the first word?" Let them run `ends-apart`.

## Prerequisites

- Walking a list once with an index.
- Taking the difference of two positions as a positive number.
