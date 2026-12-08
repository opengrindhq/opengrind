## Pattern

One pass over the list, remembering where each word was last seen.

## Key insight

When you reach one word, its closest partner is the most recent occurrence of the other word. Any older occurrence is farther away, so you never look back further.

## Questions that lead there

1. How many pairs of positions would checking every pair need for 30,000 words?
2. Suppose you stand on an occurrence of word2. Which occurrence of word1 is nearest?
3. Can an older occurrence of word1 ever beat a newer one for this word2?
4. So what do you need to remember as you walk?
5. When in the walk should you measure the gap?

## Traps

- **Comparing the first occurrences.** Ask: "Where does each word first appear, and does that tell you where they sit together?" Let them run `first-only-trap`.
- **Only measuring one direction.** Ask: "What happens when word1 comes after word2?" Let them run `order-trap`.

## Prerequisites

- Walking a list once with an index.
- Taking the difference of two positions as a positive number.
