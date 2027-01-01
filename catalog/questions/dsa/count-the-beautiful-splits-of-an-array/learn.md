## Pattern

Matching an array against itself: the Z-function for matches with the start, and a run of matches for each shift.

## Key insight

Both rules ask how far two places in the array go on matching. Against the start, one number per position answers it. For a fixed length of `nums2`, the run at one cut is the run one place to the right plus one, or zero.

## Questions that lead there

1. Show `question`. What do you need to know to name one cut?
2. How would you check one cut? Show `every-cut`, then step through it.
3. Look at the cut where all three parts have 2 elements. How many rules hold, and how much should it add?
4. How many cuts do 5,000 elements have? What happens when they are all equal?
5. `nums2` starts at position `i`. How long is `nums1`, and where does it start?
6. So what single number would tell you whether `nums1` can fit? Show `match-front`, then step through it.
7. A position lies inside an earlier match. What do you already know about it, and where does that knowledge stop?
8. Now fix the length of `nums2`. Move its start one place left. What happens to the start of `nums3`?
9. You know how far the match went from one place to the right. How many comparisons does this cut need? Show `grow-runs`, then step through it.
10. In that grid, which cut counts only because of `z`? Which counts only because of its run?

## Traps

- **Adding the two rules' counts.** Ask whether one cut can pass both. Let them run `three-ones`, where the sum gives 2 and the answer is 1.
- **Forgetting that `nums1` must be no longer than `nums2`.** `z` says how far the match goes, and it may run past the end of `nums2`. Let them run `example-1`, which gives 4 instead of 3.
- **Comparing `nums3` with the start of the array.** The second rule is about the start of `nums2`. Let them run `one-long-match`, which gives 3 instead of 1.
- **Asking for a run of exactly the length of `nums2`.** A longer run also means it fits. Let them run `repeated-fours`, which gives 5 instead of 6.

## Prerequisites

- Arrays and nested loops.
- What it means for one array to be a prefix of another.
- The Z-function helps, but the lesson builds it.
