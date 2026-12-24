## Pattern

Test every pair, but first turn each word into one small number, so a test is a single step.

## Key insight

There are only 26 letters, so a word's letters fit in one number with one bit for each letter. Two words share no letter exactly when no bit is set in both numbers.

## Questions that lead there

1. Show `question`. What makes a pair allowed, and what makes it score well?
2. The longest words score best. Why can't we just take the two longest?
3. How would you test one pair with no cleverness at all? Show `every-pair`, then step through it.
4. In that run, how many times was the set for `cab` built? Did it ever change?
5. How many pairs are there for 1,000 words, and how many letters can one test read?
6. What do we need to know about a word to test it against any other? Could we work that out once?
7. If every letter has its own flag, how many flags does a word need? Show `letter-flags`, then step through it.
8. What does the second `e` of `fee` do to its flag? What does that say about using flags for the length?
9. Put two rows of flags one above the other. What does a shared letter look like?
10. Which operation keeps only the flags that are up in both? Show `pair-check`, then step through it.
11. Did we skip any pair? So what got cheaper?

## Traps

- **Stopping at the first partner that fits.** Ask: "Could a longer partner come later?" Let them run `first-partner-trap`.
- **Using XOR for the letter test.** Ask when an XOR is zero, and whether that is the question here. Let them run `shared-letter-pair`.
- **Scoring with the number of flags.** Ask how long a word with a repeated letter is. Let them run `repeated-letters-inside`.
- **Leaving out the brackets around the AND.** In C++ and JavaScript, the comparison with zero runs first. Let them run `two-words-disjoint`.

## Prerequisites

- Two nested loops over every pair of items.
- Binary numbers, and what AND, OR and a left shift do to bits.
