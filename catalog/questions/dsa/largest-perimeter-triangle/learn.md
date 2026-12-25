## Pattern

Sort, then a greedy walk from the longest side down, with one test for each side.

## Key insight

In the sorted list, the two sides just below a side are the longest partners it can have. If they don't reach past it, no pair does, so it can be dropped. If they do, those three are the longest sides left, so no other triple has a larger perimeter.

## Questions that lead there

1. Show `question`. When do three sticks form a triangle, and what happens when the sum only matches the longest?
2. How would you find the largest perimeter with no cleverness at all? Show `every-triple`, then step through it.
3. How many triples does one sum settle? How many triples do 10,000 sticks have?
4. Take one stick as the longest side. Which two partners give it the best chance of closing?
5. If even those two don't reach past it, what about every other pair?
6. What could you do to the list first, so that those two partners are always easy to find?
7. Which side should you test first, and what do you do when it fails? Show `from-the-top`, then step through it up to the last cross.
8. Now a sum reaches past. Could any triple left have a larger perimeter? Show the last step of `from-the-top`.
9. How many sums does the walk take at most?

## Traps

- **Testing only the three longest sticks.** Ask: "One stick is far too long. Does that spoil the others?" Let them run `giant-side-trap`.
- **Counting a sum that only matches.** Ask what shape 1, 2 and 3 make. Let them run `exactly-three-no-triangle`.
- **Pairing the longest with the two shortest.** That is its worst chance of closing, not its best. Let them run `unsorted-mix`.
- **Stopping one position too early.** The three shortest sides need a test too. Let them run `three-sides-ok`.

## Prerequisites

- Sorting a list of numbers.
- The triangle rule: the two shorter sides add up to more than the longest.
