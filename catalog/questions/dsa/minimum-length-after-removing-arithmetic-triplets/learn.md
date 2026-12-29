## Pattern

Interval dynamic programming. Decide for every stretch whether it clears, short ones first. Then one pass finds the fewest values left.

## Key insight

The first value of a stretch leaves in some triple. While that triple waits, each gap inside it must clear on its own. The rest after it must clear too. All of these are shorter stretches.

## Questions that lead there

1. Show `question`. What can one move delete? What happens to the values on its two sides?
2. What if we scan once from the left and delete what we meet? Show `one-scan`, then step through it. Which three values should have gone at the end?
3. Would scanning again and again fix it? Try the fourth example, and delete 1, 4, 7 first. What is stuck?
4. Pick a stretch that you hope clears completely. What must happen to its first value?
5. Show `what-goes-first` up to the first value's move. What stops those three from leaving right now?
6. Can a value in the gap leave with a value outside it? Step through the rest of the picture.
7. Which smaller questions are left, and in what order would you answer them?
8. Show `stretches`, then step through it. Why does the triple 4, 5, 6 fail once and then work?
9. The whole list doesn't clear. What are the two choices for its last value?
10. Show `fewest-left`, then step through it. Where does each blue count come from?

## Traps

- **Scanning once and never looking back.** Ask which values become neighbours after a deletion. Let them run `nested-triples`.
- **Deleting the leftmost triple until nothing is left to delete.** Ask whether a different first move could free more. Let them run `example-4`.
- **Forgetting the gaps.** Three values can form a progression and never become neighbours. Let them run `dup-no-answer`.
- **Filling the table by first place, not by length.** A gap is then read before it is worked out. Let them run `nested-triples`.
- **Halving the sum with whole-number division.** The middle of 1 and 4 isn't 2. Compare twice the middle with the sum. Let them run `no-removal`.

## Prerequisites

- What an arithmetic progression is.
- Filling a table where each cell uses cells filled earlier.
