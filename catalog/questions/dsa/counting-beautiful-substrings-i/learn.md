## Pattern

Fix a start, grow the substring one letter at a time, and keep the two counts as you go.

## Key insight

A substring and the one that ends a letter later differ by that letter alone. So one count goes up by one, and nothing needs reading again.

## Questions that lead there

1. Show `question`. What makes the marked substring beautiful? Which two things did you check?
2. Can a single letter be beautiful? Can three letters?
3. How would you count them all with no cleverness? Show `rescan`, then step through its first row.
4. What do the orange letters tell you about that work?
5. Go one cell to the right in the grid. Which count changes, and by how much?
6. So what can you keep, and when must you empty it? Show `grow`, then step through it.
7. At `baa` the counts are not equal. Why not move on to the next start?
8. The cell `ba` has equal counts. Why is it crossed out?
9. How many cells does the grid have for 1000 letters, and how many letters do you read at each?

## Traps

- **Forgetting the product.** Equal counts are only half the rule. Ask what k is for. Let them run `example-2`.
- **Dividing the count instead of the product.** Ask for the product when both counts are 2. Let them run `product-not-count`.
- **Carrying the counts into the next start.** Ask which letters are still in the counts when a new row begins. Let them run `example-1`.
- **Giving up at unequal counts.** Ask what one more letter could do. Let them run `example-4`.
- **Stopping one letter short.** Ask which substrings end at the last letter. Let them run `pair-trap`.
- **Taking y for a vowel.** Let them run `y-is-consonant`.

## Prerequisites

- Nested loops over the start and end of a range.
- The remainder operator, to test whether one number divides another.
