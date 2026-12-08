## Pattern

Find a turning point in a sorted list, where the answer is the first item past a line.

## Key insight

The letters are sorted, so "is this letter after the target" is no for every letter up to some point and yes from then on. The first yes is the answer. If there is no yes, the answer wraps to the first letter.

## Questions that lead there

1. Does the sorted order let you skip letters? Which ones?
2. If the middle letter is not after the target, where can the answer be?
3. If the middle letter is after the target, could a letter further left also be after it?
4. What does the search return when every letter is at or before the target?
5. Should a letter equal to the target count as an answer? Check the statement.

## Traps

- **Accepting the target itself.** A letter equal to the target is not after it. Ask what the statement says about "after". Let them run `equal-letter-trap`.
- **No wrap-around.** When the target is at or past the last letter, the answer is the first letter. Let them run `past-end-trap`.

## Prerequisites

- Sorted lists and comparing letters.
- Searching a sorted range by halving it.
