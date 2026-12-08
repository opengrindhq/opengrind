## Pattern

Split the array in halves, count the pairs that cross the split, and sort as you go so the next level up can use the work.

## Key insight

Once the left half and the right half are each sorted, the pairs that cross the middle can be counted with one forward-moving pointer. For each number on the left, the right-hand numbers that qualify form a prefix of the sorted right half, and that prefix only grows as the left numbers grow. Merging the two sorted halves then gives a sorted block for the level above.

## Questions that lead there

1. How many pairs does checking every pair take when there are 50,000 numbers?
2. If both halves are sorted, which right-hand numbers qualify for the smallest left-hand number?
3. As you move to a larger left-hand number, can the set of qualifying right-hand numbers shrink?
4. Where do the pairs inside one half get counted?
5. What do you get for free from merging the two sorted halves?

## Traps

- **Counting inversions.** Ask whether a pair of 4 and 2 qualifies. Let them run `pair-tie`.
- **Doubling in 32 bits.** Ask what twice 1,200,000,000 is inside a 32-bit integer. Let them run `overflow-trap`.

## Prerequisites

- Merging two sorted lists.
- Splitting a problem in halves and combining the answers.
