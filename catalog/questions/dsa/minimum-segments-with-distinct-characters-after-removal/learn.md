## Pattern

Try all 26 letters, and solve what is left greedily in one walk: each segment runs until its next letter would repeat.

## Key insight

A cut can wait. Move it right until the next letter would repeat: the segment before it is still allowed, and the one after it only loses letters. So one walk finds the fewest segments, and it is cheap enough to do for every letter.

## Questions that lead there

1. Show `question`. What two choices do you have to make?
2. How many letters are worth deleting? Is that a lot of work?
3. Fix one letter. How would you find the fewest segments with no cleverness at all? Show `every-letter`, then step through it.
4. How many segments would that check for 100,000 letters? Which of the two choices makes it slow?
5. Show `wait` with the cut that comes early. What could the first segment still take in? Then show the cut moved.
6. Could moving a cut to the right ever add a segment?
7. So when must a segment end? What do you need to remember to notice that moment? Show `walk`, then step through it.
8. At position 6 the letter `a` was seen before. Why is there no cut?
9. The walk gives 4 for `b`. Is that the answer?

## Traps

- **Cutting at any letter seen before.** Only a copy inside the current segment matters. Ask where the segment starts. Let them run `abcde-twice`: this mistake returns 5, not 2.
- **Deleting only the most common letter.** Ask whether a rarer letter could force more cuts. Let them run `frequent-letter-trap`.
- **Splitting at the deleted letter.** The parts on both sides join up, so a segment can run across the gap. Let them run `example-1`: this mistake returns 3, not 2.
- **Forgetting the last segment.** No cut comes after it, so nothing counts it. Let them run `example-3`: this mistake returns 0, not 1.
- **Adding that last segment when nothing is left.** Let them run `example-2`: this mistake returns 1, not 0.

## Prerequisites

- Walking a string once while remembering a little.
- A map or an array of 26 places, one for each letter.
