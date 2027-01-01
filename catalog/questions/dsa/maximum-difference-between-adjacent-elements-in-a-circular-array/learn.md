## Pattern

One pass over a circular array, where the next position wraps from the last back to the first.

## Key insight

Each position owns the one pair it makes with the position after it. Visit every position, the last one too, and every pair on the ring is measured.

## Questions that lead there

1. Show `question`. How many pairs of neighbours does a ring of four numbers have?
2. How far apart are two neighbours, whichever is larger? What does that say about the sign?
3. Walk the list from front to back and compare each number with the one after it. Show `missed-pair`, then step through it. Which line never got a gap?
4. The last number has nothing after it in the list. What could you write there? Show `ring-cut`, then step through it.
5. What does that extra row cost in space?
6. Without the copy, which position should come after the last one?
7. What is the remainder of `i + 1` divided by the length, in the middle of the list and at its end? Show `one-lap`, then step through it.
8. Why does one visit to each position measure every line of the ring?
9. What happens with only two numbers?

## Traps

- **Stopping at the last number.** The pair of last and first is never measured. Let them run `wrap-gap`: it returns 96, not 99.
- **Keeping the sign, this number minus the next.** A rise counts as negative. Let them run `rise-then-fall`: it returns 3, not 4.
- **Keeping the sign, the next number minus this one.** A fall counts as negative. Let them run `example-2`: it returns 25, not 28.
- **Reading one past the end.** Looping over every position with `i + 1` and no wrap reads outside the list at the last position. Any test shows it in Python.

## Prerequisites

- A single pass over an array, keeping the largest value so far.
- Absolute value.
- The remainder operator, `%`.
