## Pattern

Two pointers at opposite ends of a sorted list. Each step places one result for good, and the sign of `a` decides which slot of the answer is filled first.

## Key insight

Along a sorted input, the results make a valley, a hill or a slope. In a valley or on a slope, the largest result left is always at one of the two ends. On a hill, the smallest one is.

## Questions that lead there

1. Show `question`. The numbers are in ascending order. Do you expect their results to be in order too?
2. What is the simplest way to get the results in order? Show `transform-all`, then step through it.
3. Look at the columns just before the sort. What shape do they make, and which part of `f` causes it?
4. In a valley, where can the largest result be? Can a column between the ends stand above both of them?
5. So which slot of the answer can we fill first? After that, what is still true of the numbers left? Show `valley`, then step through it.
6. What shape do the results make when `a` is negative? Does the same rule still work? Show `hill-from-back`, then step through it.
7. On a hill, which result can the two ends tell us for sure, and which slot does it belong in? Show `hill`, then step through it.
8. What if the two end results are equal? Which end moves?
9. What if `a` is zero? Which of the two rules covers it?

## Traps

- **Ignoring the sign of a.** Ask where the largest result sits on a hill. Let them run `trap-concave-ends`.
- **Keeping the input order.** Ask whether the results keep the order of the numbers. Let them run `trap-no-sort`.
- **Comparing distances from zero.** Ask which of -3 and 2 gives the larger result when b is 2 and a is 1. Let them run `trap-no-sort`.
- **Moving both ends on a tie.** Ask how many results one step places, and what happens to the other equal one. Let them run `trap-equal-ends`.
- **Stopping when the two positions meet.** Ask how many slots have been filled by then. Let them run `edge-one-value`.

## Prerequisites

- Sorted lists and indexes.
- Working out a formula with negative numbers.
