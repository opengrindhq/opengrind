## Pattern

Greedy, in one walk: let each piece run as long as the rule allows, and cut only when the next letter would break it.

## Key insight

Slide any cut to the right until the next letter would repeat. The piece before it still has no repeat, and the piece after it only loses letters. So waiting never adds a piece.

## Questions that lead there

1. Show `question`. What makes a piece not allowed?
2. How would you find the fewest pieces with no cleverness at all? What could the last piece be?
3. If you knew the fewest pieces for every shorter start of the string, how would you get the next count? Show `every-cut`, then step through it.
4. How many pieces does that check for 100,000 letters?
5. Look at the green last pieces. What do they have in common?
6. Show `slide` with the plan that cuts early. What happens to each piece if the first cut moves one letter right? Then show the cuts moved.
7. Could moving a cut to the right ever add a piece?
8. So when must a piece end? What do you need to remember to notice that moment? Show `walk`, then step through it.
9. After a cut, which letters does the new piece already hold?

## Traps

- **Starting the new piece empty.** Ask which piece the repeated letter belongs to. Let them run `triple-repeat`.
- **Counting only the most frequent letter.** Ask whether a cut between the two a's also separates the two b's. Let them run `paired-letters`.
- **Counting cuts instead of pieces.** Ask how many pieces a string has with no cut at all. Let them run `one-letter`.

## Prerequisites

- Sets, and checking whether a letter is in one.
- Walking a string once while remembering a little.
