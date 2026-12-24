## Pattern

Binary search over a sorted list for the first position where a test switches from false to true.

## Key insight

From position `i` to the end there are `n - i` papers, and the one at `i` has the fewest citations of them. So `h = n - i` works exactly when `citations[i] >= n - i`. Moving right, the citations never fall and the paper count drops by one, so the test switches on at most once. One check at the middle rules out about half of the positions.

## Questions that lead there

1. Show `question`. Does h = 3 work here? Does h = 5?
2. Stand at one position. How many papers are there from it to the end, and which of them has the fewest citations?
3. So what must that one paper have, for all of them to be enough? Show `scan` at its start.
4. Check the positions from the left. Why can you stop at the first one that passes? Step through `scan`.
5. When a position fails, what do you know about every position before it?
6. When a position passes, what do you know about every position after it? Show `one-switch`.
7. You check the middle position and it fails. What can you rule out?
8. And if it passes? Can you rule out the middle one itself? Show `halve`, then step through it.
9. The search ends at a position. How do you turn it into the h-index?
10. What if no paper has enough citations? Try `all-zero`.

## Traps

- **Asking for more citations than papers left.** Exactly as many is enough. Ask: "Three papers with 3 citations each: what is h?" Let them run `three-equal`.
- **Comparing the citations with the position.** Ask: "Does the position tell you how many papers come before, or how many are left?" Let them run `four-cited`.
- **Returning the position.** Ask: "How many papers are there from that position on?" Let them run `example-4`.
- **Starting hi on the last paper.** Ask: "What if even the last paper has no citations?" Let them run `all-zero`.

## Prerequisites

- Binary search on a sorted array.
- Counting the items from one position to the end of a list.
