## Pattern

Two pointers, one for each sorted list, that merge into free space. The free space is at the back, so the merge runs from the back.

## Key insight

`nums1` always has one free slot for each value still waiting in `nums2`. So if we write to the last free slot, we never write over a value we still need.

## Questions that lead there

1. Show `question`. Which slots of `nums1` are free, and how many are there?
2. What is the least clever way to get a sorted result? Show `sort-all`, then step through it.
3. Look at the list just before the sort. What did we know about it that the sort didn't use?
4. Both lists are sorted. Where is the smallest value waiting? So how would you merge from the front?
5. Which slot would you write to first, and what is in it? Show `from-front`, then step through it.
6. Where are the slots that are safe to write to? Which value belongs in the very last one?
7. Where can that largest value be? Show `from-back`, then step through it.
8. After each step, count the gray slots in `nums1` and the values waiting in `nums2`. What do you notice?
9. Can the write position ever land on a value of `nums1` that is still waiting?
10. What is left to do when `nums1` runs out first? And when `nums2` does? Show `early-stop`, then step through it.

## Traps

- **Filling from the front.** Ask what sits in the slot being written, and whether it was placed yet. Let them run `overwrite-trap`.
- **Forgetting the rest of nums2.** Ask what happens when every real value of nums1 is placed but nums2 still has some. Let them run `second-all-smaller`.
- **Reading at index -1.** Ask where i is when nums1 has no real value left, or never had one. Let them run `example-2`.
- **Treating placeholders as values.** Ask where the last real value of nums1 is. Let them run `negatives-mixed`.

## Prerequisites

- Walking a list with an index, forward and backward.
- Copying a value leaves the old one where it was.
