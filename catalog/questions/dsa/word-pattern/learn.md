## Pattern

Two lookup tables kept side by side, one from each side of a matching rule, checked on every step.

## Key insight

The rule has two directions. A letter must always mean the same word, and a word must always mean the same letter. Both tables have to agree with the current pair before the pair is accepted.

## Questions that lead there

1. For the pattern `ab` and the sentence `dog dog`, which rule breaks?
2. Why is one table not enough?
3. As you read each pair, what do you need to know about the letter so far, and about the word so far?
4. What is the first pair that could break the match? How do you know?
5. What makes the number of words matter before any comparison?

## Traps

- **Checking one direction only.** Ask: "Can two letters stand for one word?" Let them run `two-letters-one-word`.
- **Matching counts.** Ask: "Same count of letters and words, but do the repeats line up?" Let them run `same-count-wrong-order`.
- **Different lengths.** Let them run `length-mismatch` and `fewer-words-than-letters`, and ask what should happen before any comparison.

## Prerequisites

- Hash maps: looking up a key and setting it.
- Splitting a string on spaces.
