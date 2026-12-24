## Pattern

Many range queries over a list that never changes. A segment tree stores a small summary of each stretch, and a query joins the few summaries that cover its range.

## Key insight

Four numbers are enough to join two neighbouring stretches: total, best prefix, best suffix and best sum. A subarray lies in the left stretch, lies in the right one, or crosses the cut. The best that crosses is the left's best suffix plus the right's best prefix.

## Questions that lead there

1. Show `question`. How would you answer one range on its own?
2. Show `scan-again`, then step through it. Which values are read more than once? What would 100,000 queries cost?
3. Say you know the best sum of the left half and of the right half. Which subarrays does that miss?
4. Show `join` with only the two halves. Where does a crossing sum start and end? What must you know about each half to score it?
5. Show the four numbers, then the best across the cut. Work out the other three for the whole list. Why do we need them at all?
6. Can a joined stretch be joined again? What would you build with that? Show `build`, then step through it.
7. A query rarely matches one node. Which nodes can it use whole, and which can it skip? Show `answer`, then step through it.
8. On one level of the tree, how many nodes can be only partly inside the range? So what does a query cost?

## Traps

- **Forgetting the sum that crosses.** Ask which subarrays the two halves never look at. Let them run `crossing-middle`.
- **Joining in the wrong order.** Ask whether the right part's suffix really touches the left part's prefix. Let them run `example-4`.
- **Counting a missing part as zeros.** Ask whether an empty subarray is allowed here. Let them run `all-negative`.
- **A prefix that never goes past the left part.** Ask what happens when the whole left part is worth taking. Let them run `rising`.
- **Sums kept in 32 bits.** Ask how large a sum of 100,000 values can get. In C++ or Java, let them run `overflow`.

## Prerequisites

- Kadane's scan for the best subarray of one list.
- Recursion that splits a range in half.
- A binary tree stored in a list, with the children of node `k` at `2k` and `2k + 1`.
