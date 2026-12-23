## Pattern

Merge sort with a count added: before two sorted blocks are merged, count the pairs between them.

## Key insight

When both blocks are sorted, the right numbers that count for a left number are the first few of the right block. A bigger left number keeps all of them and may add more. So one pointer that only moves forward counts every pair between the blocks.

## Questions that lead there

1. Show `question`. Does (5, 2) count? Does (1, 6)?
2. How would you count them with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs is that for 50,000 numbers?
4. Suppose the later numbers were sorted. If 9 is not more than twice 5, what do you know about every number after 5?
5. What goes wrong if you sort the whole list first?
6. Take two blocks side by side. If you sort inside each one, does any left number stop being before a right number?
7. So when is a pair counted, and how many times? Show `merges`, then step through it.
8. Now look inside one square. The left number grows from 6 to 9. Can a right number that counted for 6 stop counting? Show `crossing`, then step through it.
9. In the last square, which cells were counted with no new comparison? Which were never looked at?
10. How many rounds of merging are there, and what does one round cost?

## Traps

- **Counting plain inversions.** Ask whether 4 and 2 form a pair. Let them run `pair-tie`.
- **Doubling in 32 bits.** Ask what twice 1,200,000,000 is in a 32-bit integer. Let them run `overflow-trap`.
- **Counting inside the merge loop.** The merge compares the numbers themselves, and the count compares with twice the number. Ask for the two orders on blocks `[6, 13]` and `[2, 9]`. Count first, then merge.
- **Assuming the earlier number must be bigger.** With negatives it need not be: -5 is more than twice -3. Let them run `two-negatives`.

## Prerequisites

- Merging two sorted lists.
- Splitting a problem into halves and combining the answers.
