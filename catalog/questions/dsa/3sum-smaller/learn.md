## Pattern

Sort the list, fix one value, then close two pointers in on the values after it, counting many triples from one sum.

## Key insight

In sorted order, right is the largest partner left has. So when their sum is below the target, every partner of left gives a sum below it, and all `right - left` triples count at once. When the sum is not below, every partner of right fails in the same way.

## Questions that lead there

1. Show `question`. Which three values add up to less than the target here? Does a sum equal to it count?
2. How would you count them with no cleverness at all? Show `every-triple`, then step through it.
3. How many triples is that for 3,500 values? How many does one sum settle?
4. The task names positions. If you sort the list, does the count change? Why not?
5. Now fix the first sorted value. Show `sweep`, then step to its first sum. It equals the target, and left is the smallest partner right has. Can right be in any triple that counts?
6. Step once more. This sum is below the target, and right is the largest partner left has. What about left's other partners?
7. So how many triples can you count from that one sum? How do you get the number from the two positions?
8. Step through the rest of `sweep`. How many sums were added for ten triples?
9. Why is no triple missed, and none counted twice?

## Traps

- **Adding one per step.** Ask: "How many partners did left have when you moved it?" Let them run `edge-target-at-floor`.
- **Counting a sum equal to the target.** Ask: "Is 15 less than 15?" Let them run `edge-all-equal-no-count`.
- **Moving left when the sum is too large.** Ask: "Which value can no longer be in a triple that counts?" Let them run `edge-increasing-input`.
- **A count that is too small a type.** Ask: "How many triples do 3,500 zeros make?" Let them run `large-all-zeros` in C++ or Java.

## Prerequisites

- Sorting a list, and what it costs.
- Two pointers moving inward from opposite ends.
- Counting the positions between two indices.
