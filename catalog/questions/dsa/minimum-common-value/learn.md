## Pattern

Two pointers moving forward, one through each sorted list. Each step drops one value that can't match any more.

## Key insight

When the two values differ, the smaller one can't match. Everything left in the other list is at least as big as the larger value. So drop the smaller one. The first equal pair is the smallest common value.

## Questions that lead there

1. Show `question`. Which values are in both lists, and which do we return?
2. How would you find it with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs is that for 100,000 values in each list?
4. What were we told about the lists that this never uses?
5. Look at the first value of each list, 1 and 2. Could the 1 match anything later in `nums2`? Why not?
6. So what can you do with the 1, and which value do you look at next? Show `walk`, then step through it. Ask before each step which value goes.
7. Why does a whole piece of a row or column get crossed out in one step?
8. When the two values are equal, could a smaller match still come later?
9. What if the lists share nothing? When does the walk end? Show `runs-out`, then step through it.
10. How many steps can the walk take, at most?

## Traps

- **Matching by position.** Ask: "Does a shared value have to sit at the same position in both lists?" Let them run `same-position-trap`.
- **Checking only the first value.** Ask what happens when the first value of nums1 is not in nums2. Let them run `first-value-trap`.
- **Moving both positions when the values differ.** Ask whether the larger value could still have a match ahead. Let them run `shared-at-end`.
- **Dropping the larger value.** Ask what the smaller one could still match. Let them run `example-4`.
- **Stopping one value early.** Ask whether the last value of a list is ever compared. Let them run `single-match`.

## Prerequisites

- Arrays, and a loop with a position you move yourself.
- What it means for a list to be sorted, with repeated values allowed.
