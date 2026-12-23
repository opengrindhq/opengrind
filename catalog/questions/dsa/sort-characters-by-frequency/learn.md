## Pattern

Count each character once, then write the characters out block by block in the order of their counts.

## Key insight

Writing one block changes no other character's count. So one pass of counting is enough, and the answer is one block for each character, most copies first. Only the different characters need sorting, and there are at most 62.

## Questions that lead there

1. Show `question`. What must be true about the copies of one character in the answer?
2. Which block has to come first, and what do you need to know to say so?
3. How would you build the answer one block at a time, with no cleverness at all? Show `recount`, then step through it.
4. Look down one column of that table. What happens to a character's count from round to round?
5. So how many times does the string need to be counted? Show `count`, then step through it.
6. The rows of boxes are the blocks. What is left to do with them?
7. How many things do you have to sort: the characters of the string, or the different characters? Show `write`, then step through it.
8. Two blocks have the same length. Does it matter which one goes first?
9. How many different characters can there be here, and what does that say about the sort?

## Traps

- **Folding the case.** Ask: "Are A and a the same character here?" Let them run `case-split`.
- **Sorting the string's own characters by count.** Ask: "If 1 and 2 both appear twice, can their copies be mixed?" Let them run `alternating-pairs`.
- **Keeping the order of first appearance.** Ask whether the blocks must follow the input order. Let them run `rare-first`.

## Prerequisites

- A hash map that counts occurrences.
- Sorting a small list with a custom key.
