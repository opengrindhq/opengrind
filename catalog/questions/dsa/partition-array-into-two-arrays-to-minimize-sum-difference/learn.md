## Pattern

Meet in the middle: list what each half of the input can do on its own, then join the two lists with a binary search.

## Key insight

Every first group is some numbers from the left half and the rest from the right half. Each half has few picks, so list all their sums, filed by how many numbers they use. Then each left sum needs only the nearest right sum of the matching size.

## Questions that lead there

1. Show `question`. What must be true of the two groups, besides the sums being close?
2. What if you share the numbers out from largest to smallest, always to the lighter group? Show `greedy`, then step through it.
3. How would you find the answer with no cleverness at all? Show `every-group`, then step through it.
4. How many picks is that for 30 numbers? How many picks do 15 numbers have?
5. Cut the numbers into a left half and a right half. What do you need from each half to build a first group?
6. If you take one number from the left, how many must come from the right? Show `by-size`, then step through it.
7. All the numbers sum to 4. What would a perfect first group sum to? If the left part is 3, what do you want from the right?
8. The right sums of that size are sorted. Which ones could be nearest? How do you find them quickly? Show `join`, then step through it.
9. Why is it safe to cross out the other cells in the row?
10. How many sums and how many searches is that for 30 numbers?

## Traps

- **Biggest first, to the lighter group.** Ask whether an early choice can be undone later. Let them run `greedy-trap`.
- **Ignoring the group sizes.** The best subset of any size may not be a legal group. Let them run `ignore-size-trap`.
- **Joining the same size from both halves.** Taking k from the left leaves n minus k for the right, not k. Let them run `example-3`.
- **Checking only the sum just below the target.** An exact match is missed. Let them run `example-1`.
- **Forgetting to sort each size.** A binary search needs sorted sums. Let them run `example-4`.

## Prerequisites

- Listing the subsets of a small list, for example with a bit mask.
- Binary search for the first value that is at least a target.
- What doubling does: 2^15 is 32,768, and 2^30 is about a billion.
