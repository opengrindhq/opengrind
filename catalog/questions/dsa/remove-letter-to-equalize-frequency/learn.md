## Pattern

Count the letters once, then try one change for each different letter, not one for each position.

## Key insight

Removing a letter lowers one count by one, and every copy of that letter lowers it the same way. So one try for each different letter covers every position. A letter whose count drops to zero is no longer in the word and is left out of the check.

## Questions that lead there

1. Show `question`. Which letter would you remove here, and what are the counts afterwards?
2. How would you be sure on any word, with no cleverness at all? Show `every-position`, then step through its first two steps.
3. Compare those two rows. Why are they the same? Step through the rest.
4. How many letters does this read for a word of 100 letters?
5. When you remove a letter, which counts change, and by how much?
6. So how many tries do we need? Show `one-each`, then step through it.
7. What must happen to the count before the next try?
8. The counts of `mmnnoo` agree at the start. Why is the answer still false?
9. Which letter would you remove from `aabbc`? Show `wrong-letter`, then step through it.
10. What should the check do with a letter whose last copy is gone?

## Traps

- **Always removing the most frequent letter.** Ask: "Could the rarest letter be the one to go?" Let them run `singleton-at-end`.
- **Asking only whether the counts agree already.** Ask what the counts of aabb are after one removal. Let them run `already-equal-trap`.
- **Counting a zero.** Ask what is left of ab after one removal. Let them run `two-letters`: a check that keeps the zero sees two different numbers and says false.
- **Forgetting to put the copy back.** Ask what the second try on aabb starts from. Without the copy back, it sees one a and one b and says true. Let them run `already-equal-trap`.

## Prerequisites

- Counting with a map, or with an array of 26 counts.
- A set, which keeps each number once.
