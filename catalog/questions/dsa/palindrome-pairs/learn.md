## Pattern

Cut each word at every place, and look up the one partner that each side of the cut calls for.

## Key insight

In a pair that works, the shorter word mirrors one end of the longer word, and what is left of the longer word reads the same both ways. So a word can spell its own partners, and we find them by spelling instead of trying every word.

## Questions that lead there

1. Show `question`. What do "ab" and "ba" read when joined, in each order?
2. How would you find every pair with no cleverness at all? Show `every-pair`, then step through it.
3. How many ordered pairs is that for 5,000 words? How many of them do you expect to work?
4. Show `middle` at its first stage. Compare from the two ends inward: which word runs out first?
5. Show the next stage. What does the shorter word have to be, compared with the longer one?
6. Show the last stage. What must be true of the letters left in the middle?
7. Now you hold only the longer word. How can you work out which partners to ask for?
8. If the left part reads the same both ways instead, on which side does the partner go?
9. How do you find a word by its spelling without comparing it with every word? Show `cuts`, then step through it.
10. Which cuts does an empty partner need? Which word must never be accepted as a partner?
11. In `cuts`, why do "ba" and "ab" find the same pair twice?

## Traps

- **Asking only about the right part.** Ask which word holds the middle when the longer word comes second. Let them run `mirror-only-trap`.
- **Pairing a word with itself.** Ask what "aba" finds when it asks for its own mirror image. Let them run `lone-palindrome`.
- **Leaving out the cuts at the two ends.** Ask what is left of "k" when its partner is the empty word. Let them run `empty-and-letter`.
- **Returning a pair twice.** Ask who finds the pair when both words are equally long. Let them run `red-der`.

## Prerequisites

- Slicing a string and reading it backwards.
- Finding a value by its key in a hash map.
