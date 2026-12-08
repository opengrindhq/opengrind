## Pattern

Merging two sorted sequences with one index into each, writing into free space.

## Key insight

The free slots are at the end of `nums1`, and they are the largest slots. Filling from the back means the slot you write to is never a value you still need to read.

## Questions that lead there

1. Both lists are sorted. Which value belongs in the very last slot of the result?
2. If you start writing at the front of `nums1`, what could you overwrite?
3. Which slots of `nums1` are free, and where are they?
4. Compare the last real values of the two lists. Which one belongs in the last slot?
5. Once `nums2` is used up, what about the values still left in `nums1`?

## Traps

- **Filling from the front.** Ask what sits in the slot you write to next. Let them run `overwrite-trap`.
- **Forgetting the rest of nums2.** Ask what happens when every real value of nums1 has been placed but nums2 still has values. Let them run `second-all-smaller`.
- **Treating placeholders as values.** Ask where the last real value of nums1 is. Let them run `negatives-mixed`.

## Prerequisites

- Index arithmetic on arrays.
- Two sorted sequences and a single pass over each.
