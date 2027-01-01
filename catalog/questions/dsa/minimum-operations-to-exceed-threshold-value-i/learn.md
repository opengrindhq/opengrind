## Pattern

Count instead of simulate: work out which values the operations must take, then count them in one pass.

## Key insight

Every value below `k` must be deleted, one operation each. A value of at least `k` is never the smallest while one below `k` is left, so it is never deleted.

## Questions that lead there

1. Show `question`. Which value does the first operation delete?
2. When can you stop deleting?
3. How would you carry the operations out, exactly as described? Show `smallest-first`, then step through it.
4. Why is it enough to look only at the smallest value left?
5. Look at the crossed-out columns. What do they have in common?
6. Could a column that reaches the line ever be deleted? What would have to be true first?
7. Does the order of the deletions change how many there are?
8. So what is the least you need to ask each value? Show `one-walk`, then step through it.
9. What happens to a value exactly equal to `k`?

## Traps

- **Counting values equal to `k`.** Ask: "Is 10 at least 10?" Let them run `equal-to-k`.
- **Counting each different value once.** One operation deletes one copy, so four 3s take four operations. Let them run `repeated-low`.
- **Stopping the walk at the first value that reaches `k`.** The list isn't in order, so a smaller value may come later. Let them run `example-1`.

## Prerequisites

- Arrays and a single pass over them.
- Comparing with "less than" and "at least".
- For the first approach only: a min-heap, which keeps its smallest value at the front.
