## Pattern

A greedy walk with a min-heap: keep a running total, and change an earlier choice only when the total drops below zero.

## Key insight

Every move costs the same. The most negative number passed raises the running total the most, so moving it leaves the most room for the numbers still to come.

## Questions that lead there

1. Show `question`. Add the numbers from left to right. Where does the total first drop below zero?
2. Is it ever useful to move a number that is zero or more?
3. How would you find the fewest moves with no cleverness at all? Show `every-set`, then step through it.
4. How many sets is that for 100,000 negative numbers?
5. The total has just dropped below zero. Can moving a later number repair it?
6. So which numbers could move? What does each one cost, and how much does each one raise the total?
7. What if you always move the number that caused the drop? Show `newest-goes`, then step through it. Which number should have gone?
8. Show `lowest-goes`, then step through it. At the second dip, which number moves, and why that one?
9. What has to hand you the most negative number quickly, again and again?
10. The moved numbers now sit at the end. Why can't they push a total below zero there?

## Traps

- **Moving the number that caused the dip.** Ask: "Where does the total stand after that move? Could it stand higher?" Let them run `recent-pop-trap`.
- **Treating a total of zero as a dip.** Ask whether zero is negative. Let them run `example-3`.
- **Checking the total before the new number joins the heap.** Ask: "Can the number you just added be the one that moves?" Let them run `smallest-negative-first`.
- **Checking only the sum of the whole list.** It is always at least 0. Let them run `example-1`.
- **A 32-bit running total in C++ or Java.** Ask how large the total can get. Let them run `extreme-mix`.

## Prerequisites

- Walking a list once while keeping a running total.
- A min-heap, at least as a box that hands back its smallest item.
- Saying why a greedy choice is safe, at least informally.
