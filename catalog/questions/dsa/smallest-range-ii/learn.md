## Pattern

Sort the values, then pick one cut: everything below moves up, everything above moves down.

## Key insight

Once the values are in order, a choice that sends a lower value down while a higher one goes up is never better than the same choice with the two directions swapped. So the best answer is always a single cut, and each cut's spread depends only on the two values at its edges.

## Questions that lead there

1. What is the spread if nothing moves? What if every value moves up?
2. Take two values, one smaller than the other. Is there a reason to move the smaller one down and the larger one up?
3. Once the values are in order, what does a choice of directions look like?
4. For one cut, which value sets the lowest result? Which sets the highest?
5. How many cuts are there for `n` values?

## Traps

- **Only the value above the cut can be lowest.** Ask: "Could the first value, moved up, ever be the lowest?" Let them run `lowest-raised-trap`.
- **Shrinking the spread by 2k.** Ask what happens when the high values cross below the low ones. Let them run `narrow-spread-trap`.
- **Forgetting no cut.** Ask what the spread is when the shift is large and every move makes things worse. Let them run `no-cut-best`.
- **Equal values.** When several values are the same, moving any of them the same way costs nothing. Ask why. Let them run `all-equal`.

## Prerequisites

- Sorting a list and reading it from both ends.
- Taking a minimum and a maximum over a few candidates.
