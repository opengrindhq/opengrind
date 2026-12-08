## Pattern

Visit a tree one row at a time, and reduce each row to a single number.

## Key insight

A queue of nodes holds exactly one level at a time. So each level is a batch: count it, sum it, and divide once.

## Questions that lead there

1. How many nodes can share the same depth?
2. Is the average of a level the same as averaging its values two at a time?
3. What does a missing child do to the count for its level?
4. How would you know where one level ends and the next one begins?
5. What width should the running total have when the values are large?

## Traps

- **Summing in a 32-bit integer.** Ask how large the total of a whole level can get. Let them run `overflow-sums`.
- **Folding values into a running average.** Ask whether the first value on a level counts as much as the last. Let them run `bushy-unbalanced`.

## Prerequisites

- Binary trees and their children.
- Queues, or recursion that passes the depth down.
