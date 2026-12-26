## Pattern

Dynamic programming where the state is the last letter: one best length for each letter of the alphabet.

## Key insight

Only the last letter of an ideal string decides which letters may come next. Of two strings that end with the same letter, the longer one can do everything the shorter one can. So one number per letter is enough: the longest ideal string so far that ends with it.

## Questions that lead there

1. Show `question`. Which letters can you keep, so that letters side by side are at most k places apart? Can the z join any of the others?
2. What if you keep every letter that fits the last one kept? Show `greedy`, then step through it. What did keeping the g cost?
3. Every ideal string ends at some letter. For one position, which earlier letters could come just before it?
4. Show `ending-here`, then step through it. Before each step, ask which cells will be green and what the new best will be.
5. How many pairs of positions does that check for 100,000 letters?
6. Go back to the two b's. One ends a string of 1, the other a string of 4. Is there any later letter that would rather follow the first?
7. So what is worth remembering, and how many numbers is that?
8. Show `per-letter`, then step through it. Before each step, ask which numbers are within reach, and what will be written where. Why does the f get 3 and not 6?
9. At the end, which of the numbers is the answer?

## Traps

- **Keeping every letter that fits the last one kept.** Ask what a first letter far from all the others would lock out. Let them run `first-letter-trap`.
- **Refusing a gap of exactly k.** Ask what "at most" allows. Let them run `far-pair`.
- **Leaving the letter itself out of the range.** Ask how far a letter is from its own copy. Let them run `all-same`.
- **Letting the range run off the alphabet.** Ask what the range is for a letter close to a. Let them run `example-4`.
- **Returning the number of the last letter.** Ask where the longest string has to end. Let them run `example-1`.

## Prerequisites

- Subsequences: deleting letters while keeping the order.
- Turning a letter into an index from 0 to 25.
- Storing a best value per key in an array of fixed size.
