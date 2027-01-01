## Pattern

Two pointers, one on each list, moving forward in the order the numbers come, with one running total for each list.

## Key insight

At a shared number, every path has the same choices ahead, whichever list it came along. So only the larger of the two totals can matter, and both lists carry on from it.

## Questions that lead there

1. Show `question`. Where does a path have a choice, and where has it none?
2. How would you be sure to find the best path with no cleverness at all? Show `every-jump`, then step through it.
3. Two boxes in that picture are tinted alike. What do they have in common?
4. With fifty shared numbers, how many ways on are there?
5. Two paths meet at the same shared number, one with 8 so far and one with 1. Can the one with 1 ever end up ahead?
6. So how many totals do we need to keep between one shared number and the next?
7. In what order must we read the two lists so that both reach a shared number together?
8. What happens to the two totals there? Show `merge-walk`, then step through it.
9. What if we always jumped, and never compared? Show `always-switch`.

## Traps

- **Jumping at every shared number.** Ask what the path leaves behind on its own list. Let them run `always-switch-trap`.
- **Counting the shared number twice.** Ask how many times a path reads it. Let them run `single-shared`.
- **Giving the larger total to one list only.** Ask what a path can do from the other list now. Let them run `example-1`.
- **Taking the modulo while adding.** Ask whether a wrapped total can still be compared. Let them run `random-sets`.
- **Stopping when one list ends.** Ask who adds the numbers left on the other. Let them run `no-overlap`.

## Prerequisites

- Merging two sorted lists in one pass.
- Running totals, and saying why a worse one can be dropped.
