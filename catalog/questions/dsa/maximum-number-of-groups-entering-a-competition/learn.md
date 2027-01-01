## Pattern

Greedy with growing group sizes: make each group as small as the rules allow, and count how many fit.

## Key insight

Dealt out from the smallest grade, every group beats the last on total by itself. So only the number of students matters, and `k` groups need at least 1 + 2 + ... + k of them.

## Questions that lead there

1. Show `question`. What two things must each group beat?
2. Leave the grades aside. How few students can the first group have? The second? The third?
3. Put the grades in order, smallest first. Who should go in the first group, and who in the second? Show `deal`, and step through the full groups.
4. Compare two neighbouring groups. Why must the later one have the larger total?
5. Two students are left and the next group needs four. Where can they go? Show the last step of `deal`.
6. What made us stop: the grades, or something else?
7. So what do we need to know about the input? Show `count`, then step through it.
8. Could some cleverer split make four groups from eight students? Why not?
9. What happens when the students fit the groups exactly?

## Traps

- **Refusing an exact fit.** Comparing with `<` instead of `<=` loses a group. Let them run `triangular-trap`.
- **Counting the leftovers as a group.** Ask: "How many students would that group need?" Let them run `example-3`.
- **Building groups in the given order.** Closing a group as soon as it wins on both counts fails when a high grade comes first. Let them run `example-2`.

## Prerequisites

- Loops and a running sum.
- Sorting, for the argument about totals.
