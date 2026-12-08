## Pattern

One pass over neighbouring letters, adding a small value for each pair.

## Key insight

The score is a sum over pairs of letters that sit side by side. Each pair needs only itself, so you never look more than one letter back.

## Questions that lead there

1. What is the score of a two-letter word?
2. How far is `a` from `z`? Is that the short way round or the long way?
3. Which letters does each gap use?
4. If you go through the word once, what do you need to remember at each step?
5. What do you do with each gap as you find it?

## Traps

- **Going round the alphabet.** Ask: "How far is a from z?" Let them run `a-to-z`.
- **Dropping the absolute value.** Ask what the total is when the word keeps falling. Let them run `descend-alphabet`.
- **Starting at the first letter.** Ask what the loop reads when it looks back from the first letter. Let them run `two-letters-apart`.

## Prerequisites

- Reading a string one letter at a time.
- The absolute value of a difference.
