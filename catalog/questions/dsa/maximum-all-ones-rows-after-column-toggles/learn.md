## Pattern

Count equal rows with a hash map, then check each kind of row once. Toggles on one column cancel in pairs, so only whether the leftover is even matters.

## Key insight

Rows that are all ones after the same toggles were equal before them. So the answer is the count of one kind of row, and that kind must use up exactly `k` toggles: one for each zero, and the rest in pairs that cancel.

## Questions that lead there

1. Show `question`. Take row 2, which is `0 0 1`. Which columns must be toggled to make it all ones?
2. That works for one row. What happens to the other rows? Show `try-each-row` and step to row 0.
3. Row 0's toggle would fill three rows. Why can't we use it when exactly 2 toggles must be made?
4. Row 1 needs no toggles at all. Where can the 2 toggles go so that they do no harm?
5. So what must be true of the number left over? Step through the rest of `try-each-row`.
6. Look at the rows that fill together. What do they have in common? Could two different rows both fill?
7. Then do we need to toggle anything, or only count? What would you count in one pass? Show `count-patterns`, then step through it.
8. Now each kind of row has a count. What decides whether that count can be used? Show `check-patterns`, then step through it.
9. What if `k` is a billion? Does the work change?

## Traps

- **Checking only that there are enough toggles.** Ask where the one toggle left over goes. Let them run `parity-trap`: the mistake gives 3, and the answer is 0.
- **Checking only that the gap is even.** A row can need 3 toggles when k is 1. The gap is even, but there are too few. Let them run `even-but-short`: the mistake gives 2, and the answer is 1.
- **Returning the largest count unchecked.** The most common row may not be usable. Let them run `example-4`: the mistake gives 3, and the answer is 2.
- **Toggling the matrix itself when trying a row.** The next row then starts from changed cells. Let them run `example-1`: the mistake gives 0, and the answer is 1.

## Prerequisites

- Counting with a hash map, and making a key from a list.
- Even and odd numbers.
- Reading a grid by row and column.
