## Pattern

Count each character once, then write the characters out block by block in the order of their counts.

## Key insight

Only the number of copies matters for the order. Once you have each character's count, the answer is one block per character, and there are at most 62 characters to sort. So the work is one pass to count and a tiny sort.

## Questions that lead there

1. What must be true about the copies of one character in the answer?
2. What do you need to know about each character to order the blocks?
3. How many distinct characters can the string have here?
4. If you recount the string after writing each block, how many passes do you make?
5. Do two characters with the same count need a particular order?
6. Does an uppercase letter and its lowercase form count as one character?

## Traps

- **Folding the case.** Ask: "Are A and a the same character here?" Let them run `case-split`.
- **Sorting the string's own characters by count.** Ask: "If 1 and 2 both appear twice, can their copies be mixed?" Let them run `alternating-pairs`.
- **Keeping the order of first appearance.** Ask whether the blocks must follow the input order. Let them run `rare-first`.

## Prerequisites

- A hash map that counts occurrences.
- Sorting a small list with a custom key.
